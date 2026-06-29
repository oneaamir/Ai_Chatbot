# Enterprise AI Employee Assistant

## Goal

Build this as a learning project in small, explainable phases. The final app should become an Enterprise AI Employee Assistant that can generate a daily project report, calculate pending tasks, summarize work, and draft an email.

## Learning Rules

- Do one phase at a time.
- Explain the concept before coding a phase.
- Keep the implementation beginner-friendly.
- Prefer simple code over clever abstractions.
- Do not add advanced features until the current phase works.
- Keep interview explanation notes for each phase.

## Tech Stack

- Backend: ASP.NET Core / .NET.
- Frontend: Angular.
- AI provider: OpenAI API.
- Start with a simple console or Web API call before building the full chat UI.

## Safety Rules

- Never hardcode API keys.
- Use environment variables or local user secrets for secrets.
- Do not commit `.env`, local secrets, build output, or dependency folders.
- Ask before installing new production dependencies.
- Ask before adding real email sending, Microsoft Graph, authentication, SQL, PDF/RAG, or external integrations.

## Phase Order

1. Phase 0: simple .NET AI call.
2. Phase 1: ASP.NET Core API endpoint.
3. Phase 2: Angular chat UI.
4. Phase 3: chat history in memory.
5. Phase 4: calculator tool.
6. Phase 5: employee/project/task mock tools.
7. Phase 6: report generator.
8. Phase 7: email draft generator.
9. Phase 8: dashboard for chat, tool calls, and execution steps.
10. Phase 9: advanced features only after the basics are strong.

## Done Criteria For Each Phase

- The phase runs locally.
- The main behavior is tested manually with sample prompts.
- The code is easy for a beginner to explain.
- `README.md` or `docs/phase-roadmap.md` is updated when the phase changes the architecture.

## Commands

Use these commands when available:

```powershell
.\scripts\dotnet-local.cmd --version
npm.cmd --version
```

If Codex was started through `scripts/start-codex-safe.cmd`, `dotnet` should resolve to the local SDK automatically.

If using Codex on this Windows machine and plain `npm` fails because PowerShell blocks scripts, use `npm.cmd` or `npx.cmd`.
