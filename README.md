# Enterprise AI Employee Assistant

Beginner-friendly .NET + Angular learning project for building an AI assistant phase by phase.

## Repo Shape

Keep the backend and frontend as separate apps inside the same repo:

```text
EnterpriseAIAssistant/
  backend/
    Phase0.SimpleAiCall/
    Phase1.ChatApi/
  frontend/
    Phase2.ChatUi/
  docs/
  detail.md
```

## Final Goal

The finished assistant should handle a request like:

```text
Generate today's project report, calculate pending tasks, summarize them, and draft an email to my manager.
```

We will not build that full agent immediately. We will first learn the small pieces that make it work.

## Current Status

Phase 2 is the current implementation: the backend API lives under `backend/`, and the Angular chat UI lives under `frontend/`.

- Backend: ASP.NET Core Web API with one `POST /api/chat` endpoint.
- Frontend: Angular app with a chat input, loading state, error state, and assistant response view.
- Secret handling: `OPENAI_API_KEY` stays on the backend only.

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
  backend/
    Phase0.SimpleAiCall/
    Phase1.ChatApi/
      Contracts/
      Controllers/
      Services/
    tests/
      Phase0.SimpleAiCall.Tests/
      Phase1.ChatApi.Tests/
  frontend/
    Phase2.ChatUi/
```

## Important Safety Note

Do not store API keys in source code. Use environment variables or local secret storage.

## Phase 0 Run Command

Set the API key in your local terminal, then run the console app:

```powershell
$env:OPENAI_API_KEY = "your_api_key_here"
.\scripts\dotnet-local.cmd run --project .\backend\Phase0.SimpleAiCall -- "What is AI? Explain it in 3 beginner-friendly sentences."
```

## Phase 0 Tests

Run the beginner-friendly test runner:

```powershell
.\scripts\dotnet-local.cmd run --project .\backend\tests\Phase0.SimpleAiCall.Tests
```

## Phase 1 API Concept

Phase 1 changes the shape from a console app to a layered backend API:

```text
Client request
  -> Controller
  -> Service
  -> OpenAI API over HTTPS
  -> JSON response
```

The API accepts:

```json
{
  "message": "What is an API?"
}
```

The API returns:

```json
{
  "response": "Assistant answer here"
}
```

## Phase 1 Run Command

Set the API key in your local terminal, then run the API:

```powershell
$env:OPENAI_API_KEY = "your_api_key_here"
.\scripts\dotnet-local.cmd run --project .\backend\Phase1.ChatApi --urls "http://localhost:5071"
```

In a second PowerShell terminal, test the endpoint:

```powershell
$body = @{ message = "Explain what an API is in two beginner-friendly sentences." } | ConvertTo-Json
Invoke-RestMethod -Uri "http://localhost:5071/api/chat" -Method Post -ContentType "application/json" -Body $body
```

Simple health check:

```powershell
Invoke-RestMethod -Uri "http://localhost:5071/"
```

## Phase 1 Tests

Build and run the beginner-friendly Phase 1 test runner:

```powershell
.\scripts\dotnet-local.cmd build .\backend\tests\Phase1.ChatApi.Tests\Phase1.ChatApi.Tests.csproj
.\scripts\dotnet-local.cmd .\backend\tests\Phase1.ChatApi.Tests\bin\Debug\net8.0\Phase1.ChatApi.Tests.dll
```

## Phase 1 Layer Responsibilities

- `Controllers/ChatController`: accepts HTTP requests and returns HTTP responses.
- `Services/OpenAiChatService`: validates the message, reads `OPENAI_API_KEY`, calls OpenAI, and parses the result.
- `Contracts/ChatRequest` and `ChatResponse`: define the JSON request and response shapes.
- `backend/tests/Phase1.ChatApi.Tests`: verifies service behavior and controller response mapping without calling the real OpenAI API.

## Phase 2 Frontend Concept

Phase 2 adds a separate Angular app. The browser calls your backend API, and the backend calls OpenAI:

```text
Angular UI
  -> POST http://localhost:5071/api/chat
  -> ASP.NET Core backend
  -> OpenAI API
  -> backend JSON response
  -> Angular displays the answer
```

Run the frontend in a second terminal after the backend is running:

```powershell
cd .\frontend\Phase2.ChatUi
npm.cmd start
```

Open:

```text
http://localhost:4200
```

Build the frontend:

```powershell
cd .\frontend\Phase2.ChatUi
npm.cmd run build
```
