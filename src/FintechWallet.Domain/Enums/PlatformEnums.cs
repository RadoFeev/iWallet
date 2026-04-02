namespace FintechWallet.Domain.Enums;

public enum RoleType
{
    Customer = 1,
    Admin = 2,
    Support = 3
}

public enum WalletStatus
{
    Active = 1,
    Frozen = 2,
    Closed = 3,
    PendingReview = 4
}

public enum TransactionType
{
    Deposit = 1,
    Withdrawal = 2,
    Transfer = 3,
    Reversal = 4
}

public enum TransactionStatus
{
    Pending = 1,
    Completed = 2,
    Failed = 3,
    Rejected = 4,
    UnderReview = 5
}

public enum FraudDecision
{
    None = 0,
    Approved = 1,
    Rejected = 2,
    Escalated = 3
}

public enum NotificationType
{
    Info = 1,
    Success = 2,
    Warning = 3,
    Error = 4
}

public enum SupportTicketStatus
{
    Open = 1,
    InProgress = 2,
    WaitingOnCustomer = 3,
    Resolved = 4,
    Closed = 5
}

public enum SupportTicketPriority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Urgent = 4
}
