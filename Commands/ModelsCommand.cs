using Spectre.Console;
using Spectre.Console.Cli;

namespace Pplx.Commands;

public sealed class ModelsCommand : Command
{
    private static readonly (string Name, string Description, string Context)[] SonarModels =
    [
        ("sonar", "Fast, lightweight search", "128k"),
        ("sonar-pro", "Advanced search, higher quality", "200k"),
        ("sonar-reasoning", "Search with chain-of-thought reasoning", "128k"),
        ("sonar-reasoning-pro", "Advanced reasoning with extended thinking", "128k"),
        ("sonar-deep-research", "Multi-step research with comprehensive reports", "128k"),
    ];

    public override int Execute(CommandContext context, CancellationToken ct)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn("Model")
            .AddColumn("Description")
            .AddColumn("Context");

        foreach (var (name, description, ctx) in SonarModels)
            table.AddRow(Markup.Escape(name), Markup.Escape(description), ctx);

        AnsiConsole.Write(table);
        return 0;
    }
}
