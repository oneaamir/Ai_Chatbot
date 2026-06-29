# Phase Roadmap

## Phase 0: Learn The Basics

Goal: understand one AI request and one AI response.

Build:

- A small .NET console app or minimal Web API.
- Read the API key from local environment configuration.
- Send one prompt to the OpenAI API.
- Print the response.

Current implementation:

- Console app: `backend/Phase0.SimpleAiCall`.
- Test runner: `backend/tests/Phase0.SimpleAiCall.Tests`.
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
- The Phase 0 test runner passes.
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
- Controllers for HTTP endpoints.
- Services for OpenAI/chat logic.
- DTOs or Contracts for request/response shapes.
- Basic error handling.
- Tests for service and endpoint behavior.
- Keep the backend in its own app/folder, separate from the frontend.

Current implementation:

- Web API project: `backend/Phase1.ChatApi`.
- Test runner: `backend/tests/Phase1.ChatApi.Tests`.
- Endpoint: `POST /api/chat`.
- Request JSON: `{ "message": "your question" }`.
- Response JSON: `{ "response": "assistant answer" }`.
- Layered structure:
  - `Controllers/ChatController` handles HTTP requests and responses.
  - `Services/OpenAiChatService` contains validation, API-key lookup, OpenAI calls, and response parsing.
  - `Contracts` contains request, response, and error DTOs.
  - `backend/tests/Phase1.ChatApi.Tests` verifies service behavior and controller response mapping.
- Secret source: `OPENAI_API_KEY` environment variable.
- API shape: one HTTP POST request to OpenAI, then return the assistant text as JSON.
- No Angular UI, chat history, tools, database, authentication, email, or enterprise integrations yet.

Done when:

- You can run the API locally.
- The Phase 1 test runner passes.
- You can send a POST request to `/api/chat` and receive an AI answer.
- You can explain why the API key stays on the backend instead of being sent from a frontend.

Interview explanation:

- The client sends a JSON body with one `message`.
- The controller maps the request to the `/api/chat` endpoint.
- The controller calls a service that validates the message and reads `OPENAI_API_KEY` from the local environment.
- The service sends the message to OpenAI over HTTPS.
- The service reads `output_text` from OpenAI's JSON response.
- The controller returns a clean JSON response to the caller.

## Phase 2: Angular Chat UI

Goal: create a simple UI that calls the backend.

Build:

- Angular app in `frontend/Phase2.ChatUi`.
- Chat input.
- Message list.
- Loading state.
- Error state.

Current implementation:

- Angular app: `frontend/Phase2.ChatUi`.
- Backend URL: `http://localhost:5071/api/chat`.
- Browser sends `{ "message": "..." }` to the backend.
- Browser displays `{ "response": "..." }` from the backend.
- Backend CORS allows only the local Angular dev origins `http://localhost:4200` and `http://127.0.0.1:4200`.
- No chat history, tools, database, authentication, email, Microsoft Graph, or direct OpenAI call from the browser.

Done when:

- You can run the backend locally.
- You can run the Angular app locally.
- You can send one message from the UI and see one assistant response.
- You can explain that the API key remains on the backend and is never sent to Angular.

Interview explanation:

- Angular owns the screen and user input.
- ASP.NET Core owns the OpenAI API key and OpenAI API call.
- CORS allows the local Angular dev server to call the local backend.
- Phase 2 still has no memory: the page only displays the latest answer.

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
