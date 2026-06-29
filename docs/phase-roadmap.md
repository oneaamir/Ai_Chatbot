# Phase Roadmap

## Phase 0: Learn The Basics

Goal: understand one AI request and one AI response.

Build:

- A small .NET console app or minimal Web API.
- Read the API key from local environment configuration.
- Send one prompt to the OpenAI API.
- Print the response.

Current implementation:

- Console app: `src/Phase0.SimpleAiCall`.
- Secret source: `OPENAI_API_KEY` environment variable.
- API shape: one HTTP POST request to OpenAI, then print the returned text.
- No chat UI, memory, tools, database, email, or enterprise integrations yet.

Learn:

- API keys.
- HTTP requests.
- Prompts.
- Responses.
- Basic token awareness.

Done when:

- You can run the app locally.
- You can ask "What is AI?" and see an AI answer.
- You can explain the request flow in interviews.

Interview explanation:

- The app reads a prompt from the command line.
- It reads the OpenAI API key from the local environment.
- It sends JSON to the OpenAI API over HTTPS.
- It reads `output_text` from the JSON response and prints it.

## Phase 1: Simple Backend Chat Endpoint

Goal: create a backend endpoint that accepts a user question and returns an AI answer.

Build:

- ASP.NET Core Web API.
- `/api/chat` endpoint.
- Request/response DTOs.
- Basic error handling.

## Phase 2: Angular Chat UI

Goal: create a simple UI that calls the backend.

Build:

- Angular app.
- Chat input.
- Message list.
- Loading state.
- Error state.

## Phase 3: Conversation Memory

Goal: keep previous messages in the current session.

Build:

- Message history array.
- Send conversation context to the backend.
- Demonstrate "My name is..." then "What is my name?"

## Phase 4: First Tool

Goal: let the assistant use a calculator instead of guessing arithmetic.

Build:

- Calculator function.
- Tool selection logic.
- Response that explains the calculated result.

## Phase 5: Mock Enterprise Tools

Goal: make the assistant useful with safe fake company data.

Build:

- Leave balance tool.
- Task status tool.
- Project status tool.
- No real company integration yet.

## Phase 6: Report Generator

Goal: generate a daily project report from mock task data.

Build:

- Report template.
- Project summary.
- Pending task calculation.

## Phase 7: Email Draft Generator

Goal: draft an email, but do not send it.

Build:

- Email draft tool.
- Subject and body generation.
- Copy-ready output.

## Phase 8: Dashboard

Goal: make the project easy to demo.

Build:

- Chat history view.
- Tools used view.
- Execution steps view.
- Optional token usage view.

## Phase 9: Advanced Features

Add only after the foundation is strong:

- SQL database.
- Authentication.
- PDF reader.
- RAG/document search.
- Microsoft Graph.
- Streaming responses.
- Real email sending.
