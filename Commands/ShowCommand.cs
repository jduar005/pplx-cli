using System.ComponentModel;
using Pplx.Services;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Pplx.Commands;

public sealed class ShowSettings : CommandSettings
{
    [CommandArgument(0, "<name>")]
    [Description("Conversation name")]
    public string Name { get; set; } = string.Empty;
}

public sealed class ShowCommand(ConversationStore store) : Command<ShowSettings>
{
    public override int Execute(CommandContext context, ShowSettings settings, CancellationToken ct)
    {
        var conversation = store.Load(settings.Name);
        if (conversation == null)
        {
            AnsiConsole.MarkupLine($"[red]Conversation '{Markup.Escape(settings.Name)}' not found.[/]");
            return 1;
        }

        AnsiConsole.MarkupLine($"[bold]{Markup.Escape(conversation.Name)}[/] [dim]({conversation.Model})[/]");
        AnsiConsole.MarkupLine($"[dim]Created: {conversation.CreatedAt:yyyy-MM-dd HH:mm}  Updated: {conversation.UpdatedAt:yyyy-MM-dd HH:mm}[/]");
        AnsiConsole.WriteLine();

        foreach (var msg in conversation.Messages)
        {
            var roleColor = msg.Role == "user" ? "green" : "cyan";
            var roleLabel = msg.Role == "user" ? "You" : "AI";
            AnsiConsole.MarkupLine($"[{roleColor} bold]{roleLabel}:[/]");
            AnsiConsole.WriteLine(msg.Content);
            AnsiConsole.WriteLine();
        }

        return 0;
    }
}
