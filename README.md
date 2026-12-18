# Claims Portal

An insurance claims processing portal: customers submit claims, adjusters review them, and claims move through an approval and payment workflow with role-based access and a full audit trail.

> Status: early development. This README grows with each milestone.

## Tech stack

| Layer | Technology |
|---|---|
| API | ASP.NET Core 8 Web API (C#) |
| Frontend | React + TypeScript (Vite) |
| Database | SQL Server (EF Core for CRUD, stored procedures + Dapper for reporting) |
| Auth | JWT, role-based authorization |
| Tests | xUnit |
| DevOps | Docker, GitHub Actions, Azure |

## Claim workflow

```
Submitted ──► UnderReview ──► Approved ──► Paid
                   │
                   └────────► Rejected
```

Transition rules live in the domain model (`Claim`), not in controllers or the UI, and every rule is covered by unit tests.

## Project structure

```
backend/
  src/
    ClaimsPortal.Api/             HTTP layer: controllers, auth, startup
    ClaimsPortal.Core/            Domain model and business rules (no framework dependencies)
    ClaimsPortal.Infrastructure/  Database access (EF Core, Dapper)
  tests/
    ClaimsPortal.Tests/           Unit tests (domain rules, services)
    ClaimsPortal.IntegrationTests/ API tests against a real SQL Server (Testcontainers)
frontend/
  src/
    api/        fetch wrapper used by every API call
    features/   one folder per feature (claims, dashboard, ...)
    types/      TypeScript types matching API responses
```

## API

| Method | Route | Description |
|---|---|---|
| GET | `/api/claims?status=` | List claims, optionally filtered by status |
| GET | `/api/claims/{id}` | Get one claim |
| POST | `/api/claims` | Submit a claim |
| POST | `/api/claims/{id}/review` | Start review |
| POST | `/api/claims/{id}/approve` | Approve with an amount |
| POST | `/api/claims/{id}/reject` | Reject with a reason |
| POST | `/api/claims/{id}/pay` | Mark as paid |

Errors use the standard ProblemDetails format: 400 for invalid input, 404 for unknown claims, 409 for a status change the workflow does not allow or a concurrent edit (optimistic concurrency with `rowversion`).

## Running locally

Requirements: .NET 8 SDK, Node.js 22, Docker Desktop.

```bash
# SQL Server in Docker (local development password only)
docker compose up -d

# API on http://localhost:5080 (Swagger at /swagger). Applies EF Core migrations on startup in Development.
cd backend
dotnet run --project src/ClaimsPortal.Api --launch-profile http

# Frontend on http://localhost:5173 (proxies /api to the API)
cd frontend
npm install
npm run dev
```

Run tests (integration tests start their own SQL Server container, so Docker must be running):

```bash
cd backend && dotnet test
```

## Roadmap

- [x] Solution skeleton, claim status workflow with unit tests, CI
- [x] SQL Server + EF Core persistence, Docker Compose
- [x] Claims API (submit, list, review, approve, reject, pay) with integration tests
- [ ] JWT auth with Customer / Adjuster / Admin roles
- [ ] Audit log for every change
- [ ] Adjuster grid (search, filter, paging) and admin dashboard
- [ ] Monthly report via stored procedure + Dapper
- [ ] Deploy to Azure

All data in this project is fictional.
