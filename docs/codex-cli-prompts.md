# Codex CLI Prompts

Use these prompts inside Codex CLI.

## Start Safely

From PowerShell:

```powershell
cd D:\Office\EnterpriseAIAssistant
.\scripts\start-codex-safe.cmd
```

Or directly:

```powershell
cd D:\Office\EnterpriseAIAssistant
$env:DOTNET_ROOT = "D:\Office\EnterpriseAIAssistant\.tools\dotnet"
$env:PATH = "$env:DOTNET_ROOT;$env:PATH"
codex --sandbox workspace-write --ask-for-approval on-request
```

If you want to use the PowerShell script instead, run it with a process-only execution policy bypass:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\start-codex-safe.ps1
```

## First Prompt To Give Codex

Paste this into Codex:

```text
We are building the Enterprise AI Employee Assistant phase by phase for learning.

Read AGENTS.md, README.md, and docs/phase-roadmap.md.

Start with Phase 0 only. First explain the concept and architecture in beginner-friendly language. Then create the smallest .NET app that sends one prompt to the OpenAI API and prints the response.

Use environment variables or local user secrets for the API key. Do not hardcode secrets. Keep the code simple enough for a beginner to explain. After implementation, tell me exactly how to run it and what sample prompt to test.
```

## If You Want Planning Before Code

Paste this:

```text
/plan We are starting Phase 0 only. Read AGENTS.md, README.md, and docs/phase-roadmap.md. Give me a beginner-friendly plan for the smallest .NET app that sends one prompt to the OpenAI API and prints the response. Do not code yet.
```

## After Phase 0 Works

Paste this:

```text
Phase 0 works. Review the code for beginner clarity, secret safety, and whether I can explain it in an interview. Then suggest the next smallest Phase 1 step.
```

## Useful Slash Commands

```text
/status
/permissions
/diff
/review
/plan
/exit
```
