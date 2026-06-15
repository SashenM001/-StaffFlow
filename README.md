# StaffFlow

Enterprise Employee & Leave Management System built with ASP.NET Core 8, Clean Architecture, React, and Docker.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Backend | ASP.NET Core 8, C# |
| Architecture | Clean Architecture (4 layers) |
| ORM | Entity Framework Core 9 |
| Database | Microsoft SQL Server 2022 |
| Auth | JWT Bearer Tokens |
| Frontend | React 18, TypeScript, Vite, Tailwind CSS |
| State | React Query, React Context |
| DevOps | Docker, Docker Compose, nginx |
| Docs | Swagger / OpenAPI |
| Testing | xUnit |

---

## Architecture

```
src/
├── StaffFlow.Domain/           # Entities, Enums, Repository Interfaces
├── StaffFlow.Application/      # DTOs, Service Interfaces, Service Implementations
├── StaffFlow.Infrastructure/   # EF Core DbContext, Repositories, DI Registration
└── StaffFlow.API/              # Controllers, JWT Middleware, Swagger

frontend/                       # React + TypeScript + Vite + Tailwind CSS
tests/
└── StaffFlow.Tests/            # xUnit Test Project
```

**Dependency rule:** each layer only depends on layers closer to the center. `API → Application → Domain`. Infrastructure implements Domain interfaces and is wired via DI in the API.

---

## Features

- **Employee Management** — CRUD for employees with department assignment and role-based access
- **Department Management** — Create and manage departments with employee counts
- **Leave Requests** — Employees submit requests; Managers approve or reject with comments
- **Role-Based Access Control** — Three roles: `Admin`, `Manager`, `Employee`
- **JWT Authentication** — Secure stateless auth with 8-hour token expiry
- **Swagger UI** — Full interactive API documentation at `/swagger`
- **Dockerized** — Full stack runs with a single `docker compose up` command

---

## Getting Started

### Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (for local development)
- [Node.js 20+](https://nodejs.org/) (for frontend development)

### Run with Docker (recommended)

```bash
docker compose up --build
```

| Service | URL |
|---|---|
| API (Swagger) | http://localhost:5000/swagger |
| Frontend | http://localhost:3000 |
| SQL Server | localhost:1433 |

### Run locally (without Docker)

**Terminal 1 — API**
```bash
cd src/StaffFlow.API
dotnet run
```

**Terminal 2 — Frontend**
```bash
cd frontend
npm run dev
```

API will be at `http://localhost:5036`, frontend at `http://localhost:5173`.

---

## API Endpoints

### Auth
| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/v1/auth/login` | Login and receive JWT token |

### Employees
| Method | Endpoint | Access |
|---|---|---|
| GET | `/api/v1/employees` | All roles |
| GET | `/api/v1/employees/{id}` | All roles |
| GET | `/api/v1/employees/me` | All roles |
| POST | `/api/v1/employees` | Admin only |
| PUT | `/api/v1/employees/{id}` | Admin, Manager |
| DELETE | `/api/v1/employees/{id}` | Admin only |

### Departments
| Method | Endpoint | Access |
|---|---|---|
| GET | `/api/v1/departments` | All roles |
| POST | `/api/v1/departments` | Admin only |
| PUT | `/api/v1/departments/{id}` | Admin only |
| DELETE | `/api/v1/departments/{id}` | Admin only |

### Leave Requests
| Method | Endpoint | Access |
|---|---|---|
| GET | `/api/v1/leaverequests` | Admin, Manager |
| GET | `/api/v1/leaverequests/pending` | Admin, Manager |
| GET | `/api/v1/leaverequests/my` | All roles |
| POST | `/api/v1/leaverequests` | All roles |
| PUT | `/api/v1/leaverequests/{id}/review` | Admin, Manager |
| PUT | `/api/v1/leaverequests/{id}/cancel` | Owner only |

---

## Database Schema

```
Department
  └── Employee (many)
        └── LeaveRequest (many)
        └── LeaveBalance (many)
```

Leave types: `Annual`, `Sick`, `Casual`, `Unpaid`
Leave statuses: `Pending`, `Approved`, `Rejected`, `Cancelled`

---

## Development Commands

```bash
# Build the solution
dotnet build

# Run all tests
dotnet test

# Add a new EF Core migration
dotnet ef migrations add <MigrationName> \
  --project src/StaffFlow.Infrastructure \
  --startup-project src/StaffFlow.API

# Apply migrations
dotnet ef database update \
  --project src/StaffFlow.Infrastructure \
  --startup-project src/StaffFlow.API

# Format all C# files
dotnet format
```

---

## Environment Variables

Set in `src/StaffFlow.API/appsettings.json` or via Docker Compose:

| Variable | Description |
|---|---|
| `ConnectionStrings:DefaultConnection` | SQL Server connection string |
| `Jwt:Key` | JWT signing secret (32+ characters) |
| `Jwt:Issuer` | Token issuer (`StaffFlow`) |
| `Jwt:Audience` | Token audience (`StaffFlowUsers`) |

---

## Project Structure Details

```
src/StaffFlow.Domain/
├── Entities/           # Employee, Department, LeaveRequest, LeaveBalance
├── Enums/              # Role, LeaveType, LeaveStatus
└── Interfaces/         # IRepository<T>, IEmployeeRepository, etc.

src/StaffFlow.Application/
├── DTOs/               # EmployeeDto, LeaveRequestDto, AuthDto, ApiResponse<T>
├── Interfaces/         # IEmployeeService, ILeaveRequestService, IAuthService
└── Services/           # EmployeeService, LeaveRequestService, AuthService

src/StaffFlow.Infrastructure/
├── Data/               # AppDbContext, EF Core configuration, seed data
├── Repositories/       # BaseRepository<T>, EmployeeRepository, etc.
└── Extensions/         # ServiceCollectionExtensions (DI registration)

src/StaffFlow.API/
└── Controllers/        # AuthController, EmployeesController, etc.

frontend/src/
├── api/                # Axios client, employees.ts, leaveRequests.ts
├── context/            # AuthContext (JWT state)
├── components/         # Layout, Sidebar
├── pages/              # LoginPage, DashboardPage, EmployeesPage, LeaveRequestsPage
└── types/              # Shared TypeScript interfaces
```
