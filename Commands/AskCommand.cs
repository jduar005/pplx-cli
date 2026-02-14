using System.ComponentModel;
using Pplx.Models;
using Pplx.Services;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Pplx.Commands;

public sealed class AskSettings : CommandSettings
{
    [CommandArgument(0, "<question>")]
    [Description("The question to ask")]
    public string Question { get; set; } = string.Empty;

    [CommandOption("-c|--conversation")]
    [Description("Save to named conversation")]
    public string? ConversationName { get; set; }

    [CommandOption("-m|--model")]
    [Description("Model to use (sonar, sonar-pro, sonar-reasoning, sonar-reasoning-pro, sonar-deep-research)")]
    public string? Model { get; set; }

    [CommandOption("--recency")]
    [Description("Search recency filter (hour, day, week, month, year)")]
    public string? Recency { get; set; }

    [CommandOption("-s|--system")]
    [Description("System prompt")]
    public string? SystemPrompt { get; set; }
}

public sealed class AskCommand(
    PerplexityClient client,
    ConversationStore store,
    ConfigService configService) : AsyncCommand<AskSettings>
{
    public override async Task<int> ExecuteAsync(CommandContext context, AskSettings settings, CancellationToken ct)
    {
        var config = configService.Load();
        var model = settings.Model ?? config.DefaultModel;

        // Load or create conversation
        Conversation? conversation = null;
        if (settings.ConversationName != null)
        {
            conversation = store.Load(settings.ConversationName) ?? new Conversation
            {
                Name = settings.ConversationName,
                Model = model
            };
        }

        // Build messages
        var messages = new List<ChatMessage>();

        var systemPrompt = settings.SystemPrompt ?? config.SystemPrompt;
        if (systemPrompt != null)
            messages.Add(new ChatMessage { Role = "system", Content = systemPrompt });

        // Include conversation history
        if (conversation != null)
            messages.AddRange(conversation.Messages);

        messages.Add(new ChatMessage { Role = "user", Content = settings.Question });

        var request = new PerplexityRequest
        {
            Model = model,
            Messages = messages,
            SearchRecencyFilter = settings.Recency,
            SearchDomainFilter = config.SearchDomainFilter
        };

        var fullResponse = new System.Text.StringBuilder();
        List<string>? citations = null;

        try
        {
            AnsiConsole.WriteLine();

            await foreach (var chunk in client.StreamAsync(request, ct))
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
        }
        catch (HttpRequestException ex)
        {
            AnsiConsole.MarkupLine($"[red]{Markup.Escape(ex.Message)}[/]");
            return 1;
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

        // Save to conversation if named
        if (conversation != null && fullResponse.Length > 0)
        {
            conversation.Messages.Add(new ChatMessage { Role = "user", Content = settings.Question });
            conversation.Messages.Add(new ChatMessage { Role = "assistant", Content = fullResponse.ToString() });
            store.Save(conversation);
            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine($"[dim]Saved to conversation '{conversation.Name}'[/]");
        }

        return 0;
    }
}
