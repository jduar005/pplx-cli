using System.ComponentModel;
using Pplx.Services;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Pplx.Commands;

public sealed class DeleteSettings : CommandSettings
{
    [CommandArgument(0, "<name>")]
    [Description("Conversation name")]
    public string Name { get; set; } = string.Empty;

    [CommandOption("-y|--yes")]
    [Description("Skip confirmation")]
    public bool Yes { get; set; }
}

public sealed class DeleteCommand(ConversationStore store) : Command<DeleteSettings>
{
    public override int Execute(CommandContext context, DeleteSettings settings, CancellationToken ct)
    {
        if (!store.Exists(settings.Name))
        {
            AnsiConsole.MarkupLine($"[red]Conversation '{Markup.Escape(settings.Name)}' not found.[/]");
            return 1;
        }

        if (!settings.Yes)
        {
            var confirm = AnsiConsole.Confirm($"Delete conversation '{settings.Name}'?", defaultValue: false);
            if (!confirm)
            {
                AnsiConsole.MarkupLine("[dim]Cancelled.[/]");
                return 0;
            }
        }

        store.Delete(settings.Name);
        AnsiConsole.MarkupLine($"[green]Deleted '{Markup.Escape(settings.Name)}'.[/]");
        return 0;
    }
}
