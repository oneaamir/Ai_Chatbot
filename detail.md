# Project Details

## Repo Layout

```text
EnterpriseAIAssistant/
  backend/
    Phase0.SimpleAiCall/
    Phase1.ChatApi/
    tests/
  frontend/
    Phase2.ChatUi/
  docs/
  detail.md
```

## Current Boundary

- Backend code stays under `backend/`.
- Frontend code stays under `frontend/`.
- `OPENAI_API_KEY` is read only by the backend.
- Angular calls the backend at `http://localhost:5071/api/chat`.
- The backend allows minimal local CORS for Angular development on port `4200`.

## Not Added Yet

- Chat history
- Tools
- Database
- Authentication
- Email
- Microsoft Graph
