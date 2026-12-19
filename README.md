# Library Backend

REST API and administration backend for the Library application, built with ASP.NET Core on .NET 11, Entity Framework Core 11, and PostgreSQL.

## Tech Stack

- **.NET 11** / ASP.NET Core
- **Entity Framework Core 11** with **Npgsql** (PostgreSQL)
- **JustAuthenticator** for JWT authentication
- **JustScheduler** for scheduled jobs
- **Serilog** for logging
- **Swashbuckle / OpenAPI** for API documentation
- **Scriban** for mail templates
- **Laraue.EfCoreTriggers** + **EntityFrameworkCore.Projectables** for database triggers and projected queries

## Solution Structure

| Project | Description |
| --- | --- |
| `src/Library.Api.Server` | ASP.NET Core host, controllers, authentication, Swagger, and startup configuration |
| `src/Library.Models` | Domain models and DTO records |
| `src/Library.Storage` | `AppDbContext`, EF Core migrations, and file/language services |
| `src/Library.Services` | Business services (mail, scheduling) |
| `src/Library.Query.Projections` | Query projection extensions |

## Requirements

- [.NET SDK 11.0](https://dotnet.microsoft.com/) or newer
- PostgreSQL 17 or newer (tested against PostgreSQL 18)
- `dotnet-ef` 11.x (only needed for manual migration commands):

```bash
dotnet tool install --global dotnet-ef --version 11.0.1
```

## Configuration

The backend reads its settings from `src/Library.Api.Server/appsettings.json`. This file is **not committed** to the repository, so create it locally with the following structure:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information"
    }
  },
  "database": "Server=127.0.0.1;Port=5432;Database=library;User Id=library;Password=library;",
  "jwt": "your-jwt-signing-key",
  "hash": "your-request-signing-key",
  "smtp": {
    "server": "smtp.example.com",
    "port": 587,
    "user": "user@example.com",
    "pass": "secret",
    "from": "Library <user@example.com>"
  }
}
```

| Key | Description |
| --- | --- |
| `database` | PostgreSQL connection string |
| `jwt` | Symmetric key used to sign JWT tokens |
| `hash` | Key used by the request signing middleware |
| `smtp` | Outgoing mail server settings (`port` must be a valid integer) |

> Replace all example credentials before running the application.

## Database

Create the database and user first (for example `library` / `library` with a local `library` database). The application applies pending EF Core migrations automatically on startup via `Database.Migrate()`.

To manage the database manually:

```bash
# Apply all migrations
dotnet ef database update \
  --project src/Library.Storage \
  --startup-project src/Library.Api.Server

# Add a new migration
dotnet ef migrations add <MigrationName> \
  --project src/Library.Storage \
  --startup-project src/Library.Api.Server

# List migrations
dotnet ef migrations list \
  --project src/Library.Storage \
  --startup-project src/Library.Api.Server
```

Migrations are stored in `src/Library.Storage/Migrations`. Uploaded files are stored in `../uploads` relative to the API content root (`src/uploads` when running from `src/Library.Api.Server`).

## Running the API

```bash
dotnet restore library-backend.slnx
dotnet run --project src/Library.Api.Server
```

By default the API listens on `http://localhost:5000` and exposes everything under the `/api` path base:

- **Swagger UI:** `http://localhost:5000/api/swagger`
- **Health check:** `http://localhost:5000/api/healthz`
- **Token endpoint:** `POST http://localhost:5000/api/token`
- **Uploads:** `http://localhost:5000/api/uploads/...`

Main resource routes (all under `/api`):

- `/book`, `/borrow`, `/member`, `/category`, `/barcode`, `/publisher`
- `/book_language`, `/language`, `/mail-template`, `/user`
- `/file/{name}`, `/user/me/password`, `/reset`

## Build and Publish

```bash
# Build the solution
dotnet build library-backend.slnx

# Publish the API
dotnet publish src/Library.Api.Server/Library.Api.Server.csproj -c Release
```

## Deployment

Pushing a tag matching `v*` triggers the deployment workflow (`.github/workflows/deploy.yml`). The workflow publishes a self-contained `linux-x64` build and deploys it together with `appsettings.json`.

Required repository secrets (Settings → Secrets and variables → Actions):

| Secret | Description |
| --- | --- |
| `DEPLOY_SSH_KEY` | Private SSH key authorized to run `deploy-app` on `y.robinsoft.org` |
| `DEPLOY_KNOWN_HOSTS` | `known_hosts` entries for `y.robinsoft.org` |

## Related Projects

- [library-portal](https://github.com/akinayturan/library-portal) — React admin portal that consumes this API
