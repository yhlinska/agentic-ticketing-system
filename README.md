# TeamBoard

Cross-platform web application that allows registered users to organize work tickets by team and move them through a fixed Kanban workflow.

## Tech stack

- **Backend**: ASP.NET Core (.NET 9) Web API, EF Core, PostgreSQL, JWT auth
- **Frontend**: React 19 + TypeScript, Vite
- **Email**: SMTP (Mailpit for local dev)
- **Infra**: Docker Compose (Postgres, Mailpit, backend, frontend/nginx)

## Prerequisites

Pick one of the two setups below.

### Option A — Docker (recommended)

- [Docker](https://docs.docker.com/get-docker/) with Docker Compose v2

### Option B — Run services locally

- [.NET SDK 9.0](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js 22+](https://nodejs.org/) and npm
- PostgreSQL 16 (local instance or container)
- An SMTP server for email verification, e.g. [Mailpit](https://github.com/axllent/mailpit)

## Configuration

Configuration is driven by environment variables, sourced from a `.env` file at the repo root.

1. Copy the example file and fill in real values:

   ```bash
   cp .env.example .env
   ```

2. Key variables in `.env`:

   | Variable | Purpose |
   | --- | --- |
   | `POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD` | Postgres credentials/database name |
   | `JWT_SECRET` | Signing key for JWTs — generate with `openssl rand -base64 48` |
   | `JWT_ISSUER`, `JWT_AUDIENCE`, `JWT_EXPIRY_MINUTES` | JWT token settings |
   | `FRONTEND_PORT` | Host port the frontend container is published on |
   | `FRONTEND_BASE_URL` | Public URL of the frontend; used for email verification links and CORS — must match `FRONTEND_PORT` |
   | `SMTP_FROM_ADDRESS`, `SMTP_FROM_NAME` | "From" address/name used on outgoing email |

   Docker Compose uses Mailpit as the SMTP target for all environments it ships. To send real mail through an external relay instead, edit the backend's `Smtp__Host`/`Smtp__Port`/`Smtp__User`/`Smtp__Password`/`Smtp__UseSsl` environment variables in `docker-compose.yml` directly.

3. Never commit the resulting `.env` file — it's already git-ignored.

4. For a frontend-only local run (Option B), also copy `frontend/.env.example` to `frontend/.env` and adjust `VITE_API_BASE_URL` if the backend isn't reachable at `/api`.

## Startup

### Option A — Docker Compose

```bash
docker compose up --build
```

This starts:

- **frontend** — http://localhost:8090 (or `FRONTEND_PORT` if overridden)
- **backend API** — http://localhost:8080
- **Mailpit UI** — http://localhost:8025 (view verification emails sent in dev)
- **postgres** — internal only, data persisted in the `postgres_data` volume

Stop everything with `docker compose down` (add `-v` to also drop the Postgres volume).

### Option B — Run locally without Docker

Backend:

```bash
cd backend
dotnet restore
dotnet run --project src/TicketingSystem.Api
```

The API applies EF Core migrations and reads configuration from `appsettings.json` / `appsettings.Development.json`, environment variables, or user secrets. Point `ConnectionStrings__Default` at your local Postgres instance and set the `Jwt__*` / `Smtp__*` values described above.

Frontend:

```bash
cd frontend
npm install
npm run dev
```

The dev server runs on Vite's default port and proxies API calls per `VITE_API_BASE_URL`.

## Tests

```bash
cd backend
dotnet test
```

## Linting

```bash
cd frontend
npm run lint
```
