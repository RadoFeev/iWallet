using FintechWallet.Domain.Common;
using FintechWallet.Domain.Enums;

namespace FintechWallet.Domain.Entities;

public class Notification : BaseEntity
{
    public Guid UserAccountId { get; set; }
    public UserAccount? UserAccount { get; set; }
    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public bool IsEmailSimulated { get; set; }
}

public class SupportTicket : BaseEntity
{
    public Guid UserAccountId { get; set; }
    public UserAccount? UserAccount { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public SupportTicketStatus Status { get; set; } = SupportTicketStatus.Open;
    public SupportTicketPriority Priority { get; set; } = SupportTicketPriority.Medium;
    public ICollection<SupportTicketNote> Notes { get; set; } = new List<SupportTicketNote>();
}

public class SupportTicketNote : BaseEntity
{
    public Guid SupportTicketId { get; set; }
    public SupportTicket? SupportTicket { get; set; }
    public Guid UserAccountId { get; set; }
    public string Body { get; set; } = string.Empty;
    public bool IsInternal { get; set; }
}

public class AuditLog : BaseEntity
{
    public Guid? UserAccountId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = string.Empty;
}

public class FeatureFlag : BaseEntity
{
    public string Key { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class DailyAccountSummary : BaseEntity
{
    public DateOnly SummaryDate { get; set; }
    public int TransactionCount { get; set; }
    public decimal CompletedAmount { get; set; }
    public decimal FailedAmount { get; set; }
    public int FlaggedCount { get; set; }
}
