using Microsoft.Extensions.DependencyInjection;
using Pplx.Commands;
using Pplx.Infrastructure;
using Pplx.Services;
using Spectre.Console.Cli;

// Wire up DI
var services = new ServiceCollection();
services.AddHttpClient<PerplexityClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(120);
});
services.AddSingleton<ConversationStore>();
services.AddSingleton<ConfigService>();

var registrar = new TypeRegistrar(services);

var app = new CommandApp(registrar);
app.Configure(config =>
{
    config.SetApplicationName("pplx");
    config.SetApplicationVersion("1.0.0");

    config.AddCommand<AskCommand>("ask")
        .WithDescription("Ask a one-shot question")
        .WithExample("ask", "What is quantum computing?")
        .WithExample("ask", "Latest AI news", "-c", "research")
        .WithExample("ask", "Explain X", "-m", "sonar-pro");

    config.AddCommand<ChatCommand>("chat")
        .WithDescription("Interactive conversation (REPL)")
        .WithExample("chat")
        .WithExample("chat", "work")
        .WithExample("chat", "-m", "sonar-reasoning");

    config.AddCommand<ListCommand>("list")
        .WithDescription("List saved conversations");

    config.AddCommand<ShowCommand>("show")
        .WithDescription("Show conversation history");

    config.AddCommand<DeleteCommand>("delete")
        .WithDescription("Delete a saved conversation");

    config.AddCommand<ModelsCommand>("models")
        .WithDescription("List available Sonar models");
});

return app.Run(args);
