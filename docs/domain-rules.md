# Domain Rules

## Wallet Rules

- Wallets must be active for deposits, withdrawals, and outgoing transfers
- Frozen, closed, or pending-review wallets cannot process normal operations
- Balances cannot go negative

## Transaction Rules

- Deposits and transfers support idempotency keys
- Withdrawals and transfers enforce daily limits
- Transfers require matching source and destination currencies
- High-risk transfers move to `UnderReview`

## Fraud Review Rules

- Large or bursty transfer behavior creates fraud review entries
- Admin decisions can approve or reject a reviewed transfer
- Fraud outcomes remain auditable

## Support and Ops Rules

- Support tickets track status, ownership, and notes
- Feature flags allow controlled operational rollout
- Sensitive actions should emit audit records and correlation IDs
