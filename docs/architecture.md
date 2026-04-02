# Architecture

## High-Level Modules

- `Domain`: core wallet, transaction, review, notification, support, and audit entities
- `Application`: DTOs, validators, business services, cross-cutting contracts
- `Infrastructure`: EF Core Postgres context, JWT/password services, Quartz jobs, seeding
- `Api`: HTTP surface, auth, middleware, health checks, Swagger
- `Frontend`: role-aware operations console

## Flow Overview

1. Client authenticates and receives JWT plus refresh token.
2. Controllers delegate to application services.
3. Services coordinate business rules and persistence through `IAppDbContext`.
4. Infrastructure persists state in PostgreSQL and runs scheduled jobs.
5. Notifications, support tickets, fraud reviews, and audit logs expose operational visibility.

## Markdown Diagram

```text
React UI -> ASP.NET Core API -> Application Services -> EF Core / PostgreSQL
                              -> Quartz Jobs
                              -> Serilog
                              -> Swagger / Health Checks
```
