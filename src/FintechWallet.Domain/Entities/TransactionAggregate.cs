using FintechWallet.Domain.Common;
using FintechWallet.Domain.Enums;

namespace FintechWallet.Domain.Entities;

public class WalletTransaction : BaseEntity
{
    public Guid WalletId { get; set; }
    public Wallet? Wallet { get; set; }
    public Guid? DestinationWalletId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public TransactionType Type { get; set; }
    public TransactionStatus Status { get; set; } = TransactionStatus.Pending;
    public string Reference { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? IdempotencyKey { get; set; }
    public bool IsFlaggedForReview { get; set; }
    public string? FailureReason { get; set; }
    public string? ExternalCorrelationId { get; set; }
    public ICollection<FraudReview> Reviews { get; set; } = new List<FraudReview>();

    public void MarkCompleted()
    {
        Status = TransactionStatus.Completed;
        Touch();
    }

    public void MarkUnderReview()
    {
        Status = TransactionStatus.UnderReview;
        IsFlaggedForReview = true;
        Touch();
    }

    public void MarkFailed(string reason)
    {
        FailureReason = reason;
        Status = TransactionStatus.Failed;
        Touch();
    }

    public void MarkRejected(string reason)
    {
        FailureReason = reason;
        Status = TransactionStatus.Rejected;
        Touch();
    }
}

public class FraudReview : BaseEntity
{
    public Guid WalletTransactionId { get; set; }
    public WalletTransaction? WalletTransaction { get; set; }
    public decimal RiskScore { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string AuditNotes { get; set; } = string.Empty;
    public FraudDecision Decision { get; set; } = FraudDecision.None;
    public Guid? ReviewedByUserId { get; set; }
    public DateTime? ReviewedUtc { get; set; }
}

public class IdempotencyRequest : BaseEntity
{
    public string Key { get; set; } = string.Empty;
    public string Scope { get; set; } = string.Empty;
    public Guid UserAccountId { get; set; }
    public string PayloadHash { get; set; } = string.Empty;
    public string ResponseJson { get; set; } = string.Empty;
}
