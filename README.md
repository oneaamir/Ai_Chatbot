# Enterprise AI Employee Assistant

Beginner-friendly .NET + Angular learning project for building an AI assistant phase by phase.

## Final Goal

The finished assistant should handle a request like:

```text
Generate today's project report, calculate pending tasks, summarize them, and draft an email to my manager.
```

We will not build that full agent immediately. We will first learn the small pieces that make it work.

## Current Status

Setup stage. The first development task is Phase 0: a small .NET app that sends one prompt to the OpenAI API and prints the response.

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
```

## Important Safety Note

Do not store API keys in source code. Use environment variables or local secret storage.

