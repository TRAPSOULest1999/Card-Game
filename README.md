# Card Game - Full Stack Assessment

This project is a full-stack card game application with a .NET 8 Web API backend and a React + TypeScript frontend.
It supports creating games, viewing immutable game boards, and browsing history with a focus on maintainability and debuggability.

## Table of Contents
- [Technology Stack](#technology-stack)
- [Tooling and AI Usage](#tooling-and-ai-usage)
- [Architecture](#architecture)
- [System Constraints and Design Decisions](#system-constraints-and-design-decisions)
- [Setup Instructions](#setup-instructions)
- [Running the Application](#running-the-application)
- [API Overview](#api-overview)
- [Frontend Features](#frontend-features)
- [Debugging Tips](#debugging-tips)
- [Security Considerations](#security-considerations)
- [Future Work](#future-work)

## Technology Stack

### Backend
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQLite (local persistence)
- Rate limiting middleware
- ETag and output caching
- Clean architecture / DDD-inspired layering

### Frontend
- React
- TypeScript
- Vite
- React Router
- CSS (custom styling, no UI framework)

## Tooling and AI Usage

### Development Tools
- Cursor IDE
- Vite dev server
- Swagger / OpenAPI
- SQLite browser (optional)

### AI Usage Disclaimer

AI tooling (Cursor with Codex) was used as a development assistant, not an autonomous code generator.

Used for:
- Refactoring and cleanup suggestions
- Debugging build/runtime issues
- Identifying architectural gaps
- Improving comments and naming consistency

All architectural decisions, trade-offs, constraints, and final implementations were reviewed and chosen by the developer.

## Architecture

The system uses a modular monolith with clear separation of concerns.

Backend layers:
- Api: HTTP layer (controllers, middleware)
- Application: use cases, handlers, DTOs
- Domain: core business logic and rules
- Infrastructure: persistence, repositories, EF Core

Frontend structure:
- src/features: feature-based structure (games)
- src/shared: reusable UI components and utilities
- src/config: environment/runtime configuration

### Why Monolithic (Not Microservices)
- Scope does not justify microservices
- No distributed data ownership
- Reduced operational complexity
- Easier debugging and onboarding
- Designed to be migratable later if required

## System Constraints and Design Decisions

### Architectural
- Single deployment unit
- Strict layering (no infra to domain leakage)
- Feature-based frontend structure
- API-first design

### SOLID and Maintainability
- Single-responsibility handlers and services
- Clear separation between UI, API, and domain logic
- No shared mutable state across layers
- Inline comments where logic is non-obvious

### Performance and Compute
- Rate limiting per IP (read/write separated)
- Output caching for list endpoints
- ETag caching for immutable resources
- No background jobs or polling

### Debuggability
- Centralized error envelope
- Trace IDs exposed (non-sensitive)
- Explicit loading states
- URL-driven navigation state

### Migratability
- Environment-driven configuration
- Stateless API design
- No framework coupling in domain logic
- Clear extension points for future features

## Setup Instructions

### Backend

```bash
cd backend
dotnet restore
dotnet ef database update
dotnet run
```

Note: `dotnet ef` requires the EF CLI tool. If missing:

```bash
dotnet tool install --global dotnet-ef
```

Backend runs on the URLs in `backend/src/CardGame.Api/Properties/launchSettings.json`.

Swagger UI:

```
http://localhost:5294/swagger
https://localhost:7163/swagger
```

### Frontend

```bash
cd frontend
npm install
npm run dev
```

Frontend runs on:

```
http://localhost:5173
```

### Environment Configuration

Frontend `.env`:

```env
VITE_API_BASE_URL=http://localhost:5294/api/v1
```

Backend `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "Default": "Data Source=cardgame.db"
  }
}
```

### Port Mismatch Troubleshooting

If the frontend cannot reach the API:

1) Run the backend and check the console output for the listening URL, or open:
   `backend/src/CardGame.Api/Properties/launchSettings.json`
2) Set `VITE_API_BASE_URL` in `frontend/.env` to match the backend port.
3) Restart the Vite dev server after changing `.env`.

## Running the Application

1) Start the backend API
2) Start the frontend dev server
3) Open the dashboard
4) Create a new game
5) View game board and winners
6) Browse past games

## API Overview

### Games
- `POST /games` - create a new game
- `GET /games` - paginated list of past games
- `GET /games/{id}` - fetch immutable game board

### HTTP and Caching
- `GET /games/{id}` supports ETag
- `GET /games` uses output cache (20 seconds)
- `GET /games/{id}` sets `Cache-Control: private, max-age=300`

Rate limits:
- Reads: 120 req/min/IP
- Writes: 20 req/min/IP

## Re-deal Semantics (Design Clarification)

The concept of "re-deal" is intentionally not implemented as a distinct backend operation.

From a domain perspective, a re-deal is functionally equivalent to:
- Creating a new game
- Re-dealing all cards
- Re-evaluating scores and winners

### Why there is no `POST /games/{id}/redeal`

Re-dealing an existing game would violate several constraints:

1) Immutability of game history  
Once a game is created, its state is treated as immutable. Re-dealing the same `gameId` would overwrite historical data, making it impossible to:
- Reopen past boards
- Audit outcomes
- Reason about historical consistency

2) Domain correctness  
In the real-world domain of card games, a re-deal results in a new game, not a mutation of an existing one. Treating re-deal as `create new game` reflects the domain model.

3) Data integrity and debuggability  
Overwriting an existing game would introduce:
- Temporal ambiguity (which deal is the "real" one?)
- Harder debugging and reproduction of past results
- Increased risk of accidental data loss

4) Simpler API and fewer edge cases  
Reusing `POST /games` avoids:
- Versioning a mutable resource
- Complex locking or concurrency concerns
- Special-case logic for "redealt" games

### Frontend Interpretation

On the frontend, "Re-deal" is a UX-level action implemented by:
- Calling `POST /games`
- Navigating to the newly created game board

This preserves historical integrity while providing a user-friendly interaction.

### Future Considerations (Explicitly Out of Scope)

If future requirements demanded re-dealing within the same logical session, this would require:
- Game versioning
- Event sourcing or append-only state
- Clear audit semantics

These were intentionally excluded to keep the system correct, understandable, and within scope.

## Frontend Features
- Start new game
- View immutable past games
- History navigation with preserved pagination
- Responsive centered layout

## UI Snapshots

### Dashboard
![Dashboard](frontend/public/UI-Snapshots/Dashboard.png)

### Game Board
![Game Board](frontend/public/UI-Snapshots/GamePage.png)

### Past Games
![Past Games](frontend/public/UI-Snapshots/ListGames.png)

## Debugging Tips

Backend:
- Use Swagger for request validation
- Inspect logs using trace IDs
- SQLite database can be opened directly
- Rate limits return structured 429 responses
- If running behind a proxy, IP-based rate limiting honors `X-Forwarded-For`

Frontend:
- Network tab shows ETag / 304 behavior
- API base URL resolved via config
- URL query parameters control navigation
- Errors do not expose stack traces

## Security Considerations

Implemented:
- Rate limiting (DoS mitigation)
- No secrets in frontend
- No dangerouslySetInnerHTML
- Controlled error exposure
- HTTPS-ready configuration
- Immutable resource caching
- CORS policy is permissive for local dev (lock down in production)

Out of scope by design:
- Authentication / authorization
- Multi-tenant access control
- Advanced threat modeling
- CSRF protection (no authenticated state)
- Secrets management (Vault/KMS)

## Future Work
- Unit and integration tests
- Authentication (JWT / OAuth)
- Dockerization
- CI/CD pipeline
- Game analytics
- Advanced caching strategies
- Accessibility improvements
- Server-side paging for large datasets (SQLite DateTimeOffset ordering workaround)

## Final Notes

This project prioritizes clarity over cleverness, engineering judgment over abstraction, and maintainability over premature optimization.
It is designed to be readable and approachable for new contributors.
