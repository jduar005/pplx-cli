using Pplx.Services;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Pplx.Commands;

public sealed class ListCommand(ConversationStore store) : Command
{
    public override int Execute(CommandContext context, CancellationToken ct)
    {
        var conversations = store.ListAll();
        if (conversations.Count == 0)
        {
            AnsiConsole.MarkupLine("[dim]No saved conversations.[/]");
            return 0;
        }

        var table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn("Name")
            .AddColumn("Model")
            .AddColumn("Messages")
            .AddColumn("Updated");

        foreach (var conv in conversations)
        {
            table.AddRow(
                Markup.Escape(conv.Name),
                Markup.Escape(conv.Model),
                conv.Messages.Count.ToString(),
                conv.UpdatedAt.ToString("yyyy-MM-dd HH:mm"));
        }

        AnsiConsole.Write(table);
        return 0;
    }
}
