# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project: StaffFlow

Enterprise employee and leave management system built to demonstrate skills for a .NET/C# internship. Stack mirrors Creative Software's enterprise approach: ASP.NET Core 8, Clean Architecture, Entity Framework Core, MS SQL Server, React + TypeScript, and Docker.

## Architecture — Clean Architecture (4 layers)

```
src/
  StaffFlow.Domain/          # Entities, enums, domain interfaces — no dependencies
  StaffFlow.Application/     # Business logic, DTOs, service interfaces — depends on Domain only
  StaffFlow.Infrastructure/  # EF Core DbContext, repositories — depends on Application + Domain
  StaffFlow.API/             # Controllers, middleware, DI wiring — depends on Application
frontend/                    # React + TypeScript + Vite + Tailwind
```

Dependency rule: outer layers depend on inner layers. Never reference Infrastructure from the API project directly — use dependency injection.

## Build & Run Commands

```bash
# Full stack (API + SQL Server + React frontend)
docker compose up --build

# Backend only (needs SQL Server running separately)
cd src/StaffFlow.API && dotnet run

# Frontend only
cd frontend && npm run dev

# Run all .NET tests
dotnet test

# Add EF Core migration
dotnet ef migrations add <Name> --project src/StaffFlow.Infrastructure --startup-project src/StaffFlow.API

# Apply migrations
dotnet ef database update --project src/StaffFlow.Infrastructure --startup-project src/StaffFlow.API

# Format all C# files
dotnet format
```

## C# Conventions

- PascalCase: classes, methods, properties, interfaces (prefix `I`), enums
- camelCase: local variables, method parameters
- Async methods must end in `Async` (e.g., `GetEmployeesAsync`)
- Controllers are thin — zero business logic, delegate entirely to application services
- DTOs: `{Entity}Dto` (read), `Create{Entity}Dto` (POST body), `Update{Entity}Dto` (PUT body)
- All services implement an interface from `StaffFlow.Application/Interfaces/`
- All repositories implement an interface from `StaffFlow.Domain/Interfaces/`

## API Design

- Base route prefix: `/api/v1/`
- RESTful: `GET /employees`, `GET /employees/{id}`, `POST /employees`, `PUT /employees/{id}`, `DELETE /employees/{id}`
- Consistent response wrapper: `ApiResponse<T>` with `Success`, `Data`, `Message`, `Errors` fields
- Swagger UI available at `/swagger` in Development mode

## Authentication

- JWT Bearer tokens
- Three roles: `Admin`, `Manager`, `Employee`
- Config keys in `appsettings.json`: `Jwt:Key` (min 32 chars), `Jwt:Issuer`, `Jwt:Audience`
- Use `[Authorize]` for any authenticated route, `[Authorize(Roles = "Admin")]` for admin-only

## Entity Framework Core

- DbContext: `src/StaffFlow.Infrastructure/Data/AppDbContext.cs`
- Migrations directory: `src/StaffFlow.Infrastructure/Migrations/`
- Use `--project` and `--startup-project` flags on all `dotnet ef` commands (see Build section)

## Required Environment Variables

Set in `src/StaffFlow.API/appsettings.Development.json` locally, or via Docker Compose `.env`:

| Key | Description |
|-----|-------------|
| `ConnectionStrings:DefaultConnection` | SQL Server connection string |
| `Jwt:Key` | JWT signing secret (32+ chars) |
| `Jwt:Issuer` | Token issuer (e.g., `StaffFlow`) |
| `Jwt:Audience` | Token audience (e.g., `StaffFlowUsers`) |

## Frontend (React + TypeScript)

- Located in `frontend/`, Vite-based, runs on port 5173
- API calls via Axios in `frontend/src/api/` — use the configured base URL, not hardcoded localhost
- Server state: React Query (`@tanstack/react-query`)
- Auth state: React Context (`frontend/src/context/AuthContext.tsx`)
- Styling: Tailwind CSS

## Domain Model

Core entities and their relationships:

- `Employee` — belongs to `Department`, has `ApplicationUser` (identity)
- `Department` — has many `Employee`
- `LeaveRequest` — created by `Employee`, approved/rejected by `Manager`
- `LeaveType` — Annual, Sick, Casual, Unpaid
- `LeaveBalance` — per employee per leave type per year
