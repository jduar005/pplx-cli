# pplx - Perplexity AI CLI

A lightweight, single-binary CLI for [Perplexity AI](https://www.perplexity.ai/) built with .NET 10. Streaming responses, persistent conversations, source citations, and all Sonar models.

## Quick Start

```bash
# 1. Get your API key from https://www.perplexity.ai/settings/api

# 2. Clone and publish
git clone https://github.com/jduar005/pplx-cli.git
cd pplx-cli
dotnet publish -r win-x64 -c Release        # or linux-x64, osx-arm64

# 3. Copy binary to somewhere on your PATH
cp bin/Release/net10.0/win-x64/publish/pplx.exe ~/.local/bin/   # adjust for your OS

# 4. Set your API key (one-time, persists across sessions)
setx PPLX_API_KEY "pplx-your-key-here"      # Windows (restart terminal after)
# or add to ~/.bashrc or ~/.zshrc:
export PPLX_API_KEY=pplx-your-key-here       # Linux/macOS

# 5. Ask something
pplx ask "What is quantum computing?"
```

## Installation

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (build from source)
- A [Perplexity API key](https://www.perplexity.ai/settings/api)

### Build from source

```bash
git clone https://github.com/jduar005/pplx-cli.git
cd pplx-cli
dotnet publish -r win-x64 -c Release
```

This produces a single self-contained `pplx.exe` (~37MB) at:
```
bin/Release/net10.0/win-x64/publish/pplx.exe
```

No .NET runtime needed on the target machine.

**Platform targets:**

| OS | Runtime ID | Binary |
|----|-----------|--------|
| Windows x64 | `win-x64` | `pplx.exe` |
| Linux x64 | `linux-x64` | `pplx` |
| macOS Apple Silicon | `osx-arm64` | `pplx` |
| macOS Intel | `osx-x64` | `pplx` |

### Add to PATH

Copy the published binary to a directory on your PATH:

**Windows:**
```powershell
copy bin\Release\net10.0\win-x64\publish\pplx.exe %USERPROFILE%\.local\bin\
```

**Linux/macOS:**
```bash
cp bin/Release/net10.0/linux-x64/publish/pplx ~/.local/bin/
chmod +x ~/.local/bin/pplx
```

Verify it works:
```bash
pplx --version
```

### Download prebuilt binary

Check [Releases](https://github.com/jduar005/pplx-cli/releases) for prebuilt binaries (when available).

## API Key

The API key is provided via the `PPLX_API_KEY` environment variable at **runtime**. It is never baked into the binary, stored in config files, or written to disk.

**Set it once (persists across terminal sessions):**

```powershell
# Windows (cmd) - restart terminal after
setx PPLX_API_KEY "pplx-your-key-here"

# Windows (PowerShell) - restart terminal after
[System.Environment]::SetEnvironmentVariable("PPLX_API_KEY", "pplx-your-key-here", "User")
```

```bash
# Linux/macOS - add to ~/.bashrc, ~/.zshrc, or ~/.profile
echo 'export PPLX_API_KEY=pplx-your-key-here' >> ~/.bashrc
source ~/.bashrc
```

**Or set it per-session:**
```bash
export PPLX_API_KEY=pplx-your-key-here       # Linux/macOS
set PPLX_API_KEY=pplx-your-key-here           # Windows cmd
$env:PPLX_API_KEY = "pplx-your-key-here"      # PowerShell
```

If the key is missing, `pplx` tells you exactly what to do:
```
PPLX_API_KEY environment variable is not set.
  Windows:  set PPLX_API_KEY=pplx-xxxxxxxx
  Linux:    export PPLX_API_KEY=pplx-xxxxxxxx
```

Get your key at [perplexity.ai/settings/api](https://www.perplexity.ai/settings/api).

## Usage

### Ask a question (one-shot)

```bash
pplx ask "What is quantum computing?"
pplx ask "Latest AI news" -m sonar-pro
pplx ask "Recent events" --recency day
```

Save the exchange to a named conversation with `-c`:
```bash
pplx ask "Explain transformers" -c research
pplx ask "How do they compare to RNNs?" -c research   # continues the conversation
```

### Interactive chat (REPL)

```bash
pplx chat                           # new conversation (auto-named)
pplx chat work                      # resume or create "work" conversation
pplx chat -m sonar-reasoning        # use a specific model
pplx chat -s "You are an expert."   # set a system prompt
```

Type `exit` or press `Ctrl+C` to quit. Conversations are auto-saved after each exchange.

### Manage conversations

```bash
pplx list                           # list all saved conversations
pplx show work                      # print full conversation history
pplx delete work                    # delete (asks for confirmation)
pplx delete work -y                 # delete (skip confirmation)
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

This file is created automatically when needed. You can also create it manually.

**Data locations:**

| What | Where |
|------|-------|
| Config | `~/.pplx/config.json` |
| Conversations | `~/.pplx/conversations/{name}.json` |
| API key | `PPLX_API_KEY` environment variable (not on disk) |

## Command Reference

```
pplx ask <question>     Ask a one-shot question
  -c, --conversation    Save to named conversation
  -m, --model           Model to use (default: sonar)
  -s, --system          System prompt
  --recency             Search recency filter (hour, day, week, month, year)

pplx chat [name]        Interactive conversation (REPL)
  -m, --model           Model to use
  -s, --system          System prompt

pplx list               List saved conversations
pplx show <name>        Show conversation history
pplx delete <name>      Delete a saved conversation
  -y, --yes             Skip confirmation

pplx models             List available Sonar models
pplx --version          Show version
pplx --help             Show help
```

## License

MIT
