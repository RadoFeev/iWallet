# API Overview

## Main Areas

- `api/auth`: registration, login, refresh, password lifecycle, profile, sessions
- `api/users`: current user data and role management
- `api/wallets`: wallet CRUD-style operations, status changes, summaries, beneficiaries
- `api/transactions`: deposit, withdrawal, transfer, search, transaction details
- `api/notifications`: notification center operations
- `api/support-tickets`: ticket lifecycle and notes
- `api/admin`: dashboard, fraud queue, audit logs, feature flags, analytics/search placeholders
- `api/reports`: summary metrics and CSV export
- `api/system`: service status and environment/version endpoints

## Current Scope

The repository already exposes more than 30 meaningful HTTP endpoints and is structured to expand cleanly with additional controllers, request models, and query patterns.
