# Enterprise AI Employee Assistant

Beginner-friendly .NET + Angular learning project for building an AI assistant phase by phase.

## Final Goal

The finished assistant should handle a request like:

```text
Generate today's project report, calculate pending tasks, summarize them, and draft an email to my manager.
```

We will not build that full agent immediately. We will first learn the small pieces that make it work.

## Current Status

Phase 0 is the current implementation: a small .NET console app sends one prompt to the OpenAI API and prints the response.

## Recommended Flow

1. Learn the concept.
2. Draw the architecture.
3. Implement the smallest working version.
4. Test with sample prompts.
5. Write interview notes explaining what was built.

## Project Structure

```text
EnterpriseAIAssistant/
  AGENTS.md
  README.md
  docs/
    codex-cli-prompts.md
    phase-roadmap.md
    setup.md
  scripts/
    enter-dev-shell.ps1
    start-codex-safe.ps1
  src/
    Phase0.SimpleAiCall/
```

## Important Safety Note

Do not store API keys in source code. Use environment variables or local secret storage.

## Phase 0 Run Command

Set the API key in your local terminal, then run the console app:

```powershell
$env:OPENAI_API_KEY = "your_api_key_here"
.\scripts\dotnet-local.cmd run --project .\src\Phase0.SimpleAiCall -- "What is AI? Explain it in 3 beginner-friendly sentences."
```
