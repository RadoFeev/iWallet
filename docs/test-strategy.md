# Test Strategy

## Goals

- Protect core wallet and transaction rules
- Verify API contracts and authorization boundaries
- Exercise persistence against PostgreSQL
- Validate the user-facing shell with Playwright

## Layers

- Unit tests: domain rules, validators, auth flows, idempotency, transfer logic
- API tests: status codes, auth protection, validation behavior, seeded flows
- Integration tests: PostgreSQL persistence using Testcontainers
- E2E tests: smoke-level UI navigation and key page visibility

## Expansion Path

- Add more admin/support contract tests
- Add concurrency and retry failure simulations
- Add frontend component tests and richer Playwright flows
