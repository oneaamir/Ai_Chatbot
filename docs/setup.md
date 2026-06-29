# Setup Notes

## Current Local Setup

Observed on this machine:

- Codex CLI is installed.
- Node is installed.
- `npm.cmd` and `npx.cmd` work.
- Plain `npm` may fail in PowerShell because script execution is blocked.
- Windows `git` is not available on PATH.
- A workspace-local .NET SDK was installed at `.tools/dotnet`.
- WSL2 is available and has Git.

## Safe Codex Mode

Use this for normal local work:

```powershell
codex --sandbox workspace-write --ask-for-approval on-request
```

This allows Codex to work in the project folder while asking before risky actions.

## API Key

Do not paste API keys into code.

For a temporary PowerShell session:

```powershell
$env:OPENAI_API_KEY = "your_api_key_here"
```

For .NET user secrets, ask Codex to set them up after the .NET project exists.

## Node Commands

Use:

```powershell
npm.cmd --version
npx.cmd --version
```

If `npm` fails but `npm.cmd` works, use `npm.cmd` in PowerShell.

## .NET SDK

This workspace has a local .NET SDK:

```powershell
.\.tools\dotnet\dotnet.exe --version
```

To make `dotnet` resolve to the local SDK in the current PowerShell session:

```powershell
.\scripts\enter-dev-shell.ps1
```

If PowerShell blocks `.ps1` files, use the `.cmd` wrapper:

```powershell
.\scripts\dotnet-local.cmd --version
.\scripts\start-codex-safe.cmd
```

## Git

If Windows Git is still unavailable, use WSL Git for basic repository checks:

```powershell
wsl --cd /mnt/d/Office/EnterpriseAIAssistant git status
```

Installing Git for Windows later is recommended so Codex can use `git` directly from PowerShell.

This project has already been initialized as a Git repository on branch `main` using WSL Git. The local `.tools/` folder is ignored so the downloaded .NET SDK is not committed.
