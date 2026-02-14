# pplx - Perplexity AI CLI

A lightweight, single-binary CLI for [Perplexity AI](https://www.perplexity.ai/) built with .NET 10. Features persistent conversations, real-time SSE streaming, source citations, and multiple Sonar models.

## Features

- **Streaming responses** - Real-time SSE streaming, see answers as they arrive
- **Persistent conversations** - Save, resume, and manage named conversations
- **Source citations** - Every response includes numbered source URLs
- **Multiple models** - sonar, sonar-pro, sonar-reasoning, sonar-deep-research
- **Recency filters** - Limit search to last hour, day, week, month, or year
- **Single-file binary** - Publish as a self-contained executable (~70MB)
- **Cross-platform** - Windows, Linux, macOS

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (for building from source)
- A [Perplexity API key](https://www.perplexity.ai/settings/api)

## Setup

```bash
# Clone and build
git clone https://github.com/yourusername/pplx-cli.git
cd pplx-cli
dotnet build

# Set your API key (required)
export PPLX_API_KEY=pplx-xxxxxxxx          # Linux/macOS
set PPLX_API_KEY=pplx-xxxxxxxx             # Windows cmd
$env:PPLX_API_KEY = "pplx-xxxxxxxx"        # PowerShell
```

> **Security**: The API key is read from the environment variable only. It is never written to disk or stored in config files.

## Usage

### One-shot questions

```bash
pplx ask "What is quantum computing?"
pplx ask "Latest AI news" -m sonar-pro
pplx ask "Recent events" --recency day
pplx ask "Explain transformers" -c research    # Save to named conversation
```

### Interactive chat (REPL)

```bash
pplx chat                                      # New conversation
pplx chat work                                 # Resume named conversation
pplx chat -m sonar-reasoning                   # Use specific model
```

Type `exit` or press `Ctrl+C` to quit. Conversations are auto-saved after each exchange.

### Manage conversations

```bash
pplx list                        # List saved conversations
pplx show work                   # Print full conversation history
pplx delete work                 # Delete (with confirmation)
pplx delete work -y              # Delete (skip confirmation)
```

### List models

```bash
pplx models
```

## Models

| Model | Description | Context |
|-------|-------------|---------|
| `sonar` | Fast, lightweight search (default) | 128k |
| `sonar-pro` | Advanced search, higher quality | 200k |
| `sonar-reasoning` | Search with chain-of-thought reasoning | 128k |
| `sonar-reasoning-pro` | Advanced reasoning with extended thinking | 128k |
| `sonar-deep-research` | Multi-step research with comprehensive reports | 128k |

## Configuration

Optional config file at `~/.pplx/config.json`:

```json
{
  "default_model": "sonar",
  "system_prompt": "You are a helpful research assistant.",
  "search_domain_filter": ["arxiv.org", "github.com"]
}
```

Conversations are stored as JSON at `~/.pplx/conversations/{name}.json`.

## Build & Publish

```bash
# Debug build
dotnet build

# Single-file self-contained binary
dotnet publish -r win-x64 -c Release         # Windows
dotnet publish -r linux-x64 -c Release        # Linux
dotnet publish -r osx-arm64 -c Release        # macOS Apple Silicon
```

The output binary is at `bin/Release/net10.0/{rid}/publish/pplx` (or `pplx.exe` on Windows).

## Architecture

```
~15 files, ~750 lines of C#

Program.cs                    DI wiring + command registration
Commands/                     Spectre.Console.Cli commands (ask, chat, list, show, delete, models)
Services/
  PerplexityClient.cs         SSE streaming via IAsyncEnumerable<StreamResponse>
  ConversationStore.cs        JSON file CRUD in ~/.pplx/conversations/
  ConfigService.cs            Config load/save from ~/.pplx/config.json
Models/                       DTOs for API request/response, conversations, config
Infrastructure/               Spectre.Console.Cli ↔ MS DI bridge
```

**Dependencies**: Spectre.Console (terminal UI), Microsoft.Extensions.DependencyInjection, Microsoft.Extensions.Http. Everything else is built into .NET 10.

## License

MIT
