# TodoApp

A full-stack todo application built with ASP.NET Core 10, featuring JWT authentication, tag management, subtasks, comments, and todo sharing.

## Architecture

```
┌─────────────────────────────────────────────────────┐
│                     Browser                         │
└───────────────────────┬─────────────────────────────┘
                        │ HTTPS (cookie auth)
┌───────────────────────▼─────────────────────────────┐
│              TodoApp.Web (MVC)                      │
│         ASP.NET Core 10 · Razor Views               │
│         Cookie authentication                       │
│         Azure Blob Data Protection                  │
└───────────────────────┬─────────────────────────────┘
                        │ HTTP · Bearer JWT
┌───────────────────────▼─────────────────────────────┐
│              TodoApp.Api (REST API)                 │
│         ASP.NET Core 10 · JWT Bearer auth           │
│         EF Core 10 · Rate limiting                  │
│         Scalar API docs (/scalar/v1)                │
└───────────────────────┬─────────────────────────────┘
                        │
          ┌─────────────┴─────────────┐
          │                           │
┌─────────▼──────────┐    ┌──────────▼──────────┐
│  PostgreSQL         │    │  SendGrid / MailHog  │
│  (Supabase prod)    │    │  Email delivery      │
│  (Docker local)     │    └─────────────────────┘
└────────────────────┘
```

## Projects

| Project | Description |
|---------|-------------|
| `TodoApp.Api` | REST API — business logic, data access, JWT auth |
| `TodoApp.Web` | MVC frontend — Razor views, cookie auth, calls the API |
| `TodoApp.Tests` | Unit and integration tests |
| `infrastructure/` | Pulumi C# — Azure infrastructure as code |

## Tech Stack

- **Runtime**: .NET 10
- **API**: ASP.NET Core Web API, EF Core 10, Npgsql
- **Web**: ASP.NET Core MVC, Bootstrap 5
- **Auth**: ASP.NET Core Identity + JWT (API) / Cookie (Web)
- **Database**: PostgreSQL — Supabase (production), Docker (local)
- **Email**: SendGrid (production), MailHog (local)
- **Infrastructure**: Azure Container Apps (scale-to-zero), Pulumi C#
- **Registry**: Docker Hub

## Local Development

### Prerequisites

- .NET 10 SDK
- Docker Desktop

### Setup

1. Copy the environment file and fill in values:
   ```bash
   cp .env.example .env
   ```

2. Start all services:
   ```bash
   docker compose up --build
   ```

   | Service | URL |
   |---------|-----|
   | Web app | http://localhost:8080 |
   | API | http://localhost:8081 |
   | API docs | http://localhost:8081/scalar/v1 |
   | MailHog | http://localhost:8025 |

### Running without Docker

Set user secrets for `TodoApp.Api`:

```bash
cd TodoApp.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<postgres-connection-string>"
dotnet user-secrets set "Jwt:Secret" "<min-32-char-secret>"
```

Then run both projects:

```bash
dotnet run --project TodoApp.Api
dotnet run --project TodoApp.Web
```

### Running Tests

```bash
dotnet test
```

## Deployment

Infrastructure is provisioned with Pulumi on Azure Container Apps.

### First deploy

```powershell
.\deploy.ps1
```

This provisions all Azure resources and prompts for any secrets not yet stored in Pulumi config.

### Update app (build + push + deploy)

```powershell
.\update-app.ps1
```

Builds both Docker images, pushes to Docker Hub, and updates both Container Apps with a new revision.

## Infrastructure (Azure)

```
Azure Container Apps Environment
├── todoapp-api   (0.5 vCPU, 1Gi, scale 0–3)
└── todoapp-web   (0.5 vCPU, 1Gi, scale 0–3)

Supporting resources
├── Log Analytics Workspace  (30-day retention)
└── Storage Account          (Data Protection keys)

External
├── Supabase PostgreSQL      (database)
└── SendGrid                 (email)
```

All secrets are stored encrypted in Pulumi config. No secrets are committed to source control.

## Secrets Management

| Environment | Method |
|-------------|--------|
| Local (Docker) | `.env` file (gitignored) |
| Local (dotnet run) | `dotnet user-secrets` |
| Production | Pulumi encrypted config → Azure Container App secrets |
