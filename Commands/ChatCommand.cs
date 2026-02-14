using System.ComponentModel;
using Pplx.Models;
using Pplx.Services;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Pplx.Commands;

public sealed class ChatSettings : CommandSettings
{
    [CommandArgument(0, "[name]")]
    [Description("Conversation name (creates new or resumes existing)")]
    public string? Name { get; set; }

    [CommandOption("-m|--model")]
    [Description("Model to use")]
    public string? Model { get; set; }

    [CommandOption("-s|--system")]
    [Description("System prompt")]
    public string? SystemPrompt { get; set; }
}

public sealed class ChatCommand(
    PerplexityClient client,
    ConversationStore store,
    ConfigService configService) : AsyncCommand<ChatSettings>
{
    public override async Task<int> ExecuteAsync(CommandContext context, ChatSettings settings, CancellationToken ct)
    {
        var config = configService.Load();
        var model = settings.Model ?? config.DefaultModel;
        var name = settings.Name ?? $"chat-{DateTime.UtcNow:yyyyMMdd-HHmmss}";

        var conversation = store.Load(name) ?? new Conversation
        {
            Name = name,
            Model = model
        };

        var systemPrompt = settings.SystemPrompt ?? config.SystemPrompt;

        if (conversation.Messages.Count > 0)
            AnsiConsole.MarkupLine($"[dim]Resuming conversation '{name}' ({conversation.Messages.Count} messages)[/]");
        else
            AnsiConsole.MarkupLine($"[dim]New conversation '{name}' using {model}[/]");

        AnsiConsole.MarkupLine("[dim]Type 'exit' or press Ctrl+C to quit.[/]");
        AnsiConsole.WriteLine();

        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

        while (!cts.Token.IsCancellationRequested)
        {
            string input;
            try
            {
                AnsiConsole.Markup("[green]> [/]");
                input = Console.ReadLine() ?? string.Empty;
            }
            catch (OperationCanceledException)
            {
                break;
            }

            if (string.IsNullOrWhiteSpace(input))
                continue;

            if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                break;

            // Build messages
            var messages = new List<ChatMessage>();
            if (systemPrompt != null)
                messages.Add(new ChatMessage { Role = "system", Content = systemPrompt });
            messages.AddRange(conversation.Messages);
            messages.Add(new ChatMessage { Role = "user", Content = input });

            var request = new PerplexityRequest
            {
                Model = model,
                Messages = messages,
                SearchDomainFilter = config.SearchDomainFilter
            };

            var fullResponse = new System.Text.StringBuilder();
            List<string>? citations = null;

            try
            {
                AnsiConsole.WriteLine();

                await foreach (var chunk in client.StreamAsync(request, cts.Token))
                {
                    if (chunk.Content != null)
                    {
                        AnsiConsole.Write(Markup.Escape(chunk.Content));
                        fullResponse.Append(chunk.Content);
                    }

                    if (chunk.Citations != null)
                        citations = chunk.Citations;
                }

                AnsiConsole.WriteLine();
            }
            catch (OperationCanceledException)
            {
                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine("[yellow]Interrupted.[/]");
                break;
            }
            catch (HttpRequestException ex)
            {
                AnsiConsole.MarkupLine($"[red]{Markup.Escape(ex.Message)}[/]");
                continue;
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("PPLX_API_KEY"))
            {
                AnsiConsole.MarkupLine($"[red]{Markup.Escape(ex.Message)}[/]");
                return 1;
            }

            // Display citations
            if (citations is { Count: > 0 })
            {
                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine("[blue]Sources:[/]");
                for (var i = 0; i < citations.Count; i++)
                    AnsiConsole.MarkupLine($"  [dim]{i + 1}.[/] [link]{Markup.Escape(citations[i])}[/]");
            }

            AnsiConsole.WriteLine();

            // Save after each exchange
            if (fullResponse.Length > 0)
            {
                conversation.Messages.Add(new ChatMessage { Role = "user", Content = input });
                conversation.Messages.Add(new ChatMessage { Role = "assistant", Content = fullResponse.ToString() });
                store.Save(conversation);
            }
        }

        AnsiConsole.MarkupLine($"[dim]Conversation '{name}' saved.[/]");
        return 0;
    }
}
