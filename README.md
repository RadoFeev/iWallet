# Fintech Wallet Platform

Fintech Wallet Platform is a production-style full-stack portfolio project built around realistic wallet operations, fraud review, auditability, role-based access, reporting, and support tooling. The repository is structured to grow into a 10,000+ line fintech-style modular monolith rather than a tutorial CRUD sample.

## Why this feels like a real product

- Distinct customer, admin, and support experiences
- Wallet operations with business rules, review thresholds, and idempotency support
- Audit logs, notifications, support tickets, feature flags, and reporting
- Background jobs, structured logging, Swagger, health checks, Docker, and CI
- Unit, API, integration, and Playwright test layers

## Tech Stack

- Backend: ASP.NET Core Web API (.NET 8)
- Frontend: React + TypeScript + Vite
- Database: PostgreSQL + EF Core
- Auth: JWT + refresh tokens
- Validation: FluentValidation
- Background jobs: Quartz.NET
- Logging: Serilog
- API docs: Swagger
- Testing: xUnit, FluentAssertions, Moq, Testcontainers, Playwright

## Architecture Overview

- `src/FintechWallet.Domain`: entities, enums, value objects, domain rules
- `src/FintechWallet.Application`: DTOs, validators, service layer, contracts
- `src/FintechWallet.Infrastructure`: EF Core, Postgres integration, auth helpers, jobs, seeding
- `src/FintechWallet.Api`: controllers, middleware, auth, Swagger, health checks
- `frontend/`: React operations console
- `tests/`: unit, API, integration, and e2e coverage
- `docs/`: architecture, domain rules, API overview, and test strategy

## Demo Credentials

- Customer: `customer@fintechwallet.local` / `Customer123!`
- Admin: `admin@fintechwallet.local` / `Admin123!`
- Support: `support@fintechwallet.local` / `Support123!`
- Reset code for local development: `DEMO-RESET-CODE`

## Local Setup

1. Install .NET 8 SDK, Node 22+, and Docker.
2. Start PostgreSQL with Docker or a local instance.
3. Update `src/FintechWallet.Api/appsettings.json` if needed.
4. Run the API:

```bash
dotnet run --project src/FintechWallet.Api/FintechWallet.Api.csproj
```

5. Run the frontend:

```bash
cd frontend
npm install
npm run dev
```

6. Open Swagger at `http://localhost:8080/swagger`.

## Docker Setup

```bash
docker-compose up --build
```

This starts PostgreSQL, the API on `http://localhost:8080`, and the React app on `http://localhost:5173`.

## Environment Variables

- `ConnectionStrings__Postgres`
- `Jwt__Issuer`
- `Jwt__Audience`
- `Jwt__SecretKey`
- `Fraud__ReviewThresholdAmount`
- `Fraud__HighRiskAmount`
- `Fraud__MaxTransfersPerHour`
- `VITE_API_URL`

## Database and Migrations

The starter currently seeds demo data with `EnsureCreated` for fast local onboarding. The intended next step is to add EF Core migrations and move seed execution behind startup/migration orchestration for production-style evolution.

## Test Suites

```bash
dotnet test tests/FintechWallet.UnitTests/FintechWallet.UnitTests.csproj
dotnet test tests/FintechWallet.ApiTests/FintechWallet.ApiTests.csproj
dotnet test tests/FintechWallet.IntegrationTests/FintechWallet.IntegrationTests.csproj
cd tests/FintechWallet.E2ETests && npm install && npm test
```

## CI/CD

GitHub Actions runs restore, build, backend tests, frontend build validation, and a Playwright stage placeholder via `.github/workflows/ci.yml`.

## Future Improvements

- Add EF Core migrations and richer repository/query abstractions
- Expand admin analytics and CSV/PDF exports
- Add Redis-backed caching and distributed rate limits
- Replace demo frontend data with live API hooks and richer table UX
- Expand API and integration coverage around admin/support flows

## Why this is a strong portfolio project

It demonstrates architecture, business-rule thinking, operational concerns, QA depth, and full-stack delivery in a regulated-style domain where auditability and correctness matter.
