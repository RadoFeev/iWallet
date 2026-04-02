using FintechWallet.Domain.Enums;

namespace FintechWallet.Application.DTOs;

public record FraudReviewDecisionRequest(Guid ReviewId, FraudDecision Decision, string AuditNotes);
public record FraudReviewDto(Guid Id, Guid TransactionId, decimal RiskScore, string Reason, FraudDecision Decision, string AuditNotes, DateTime CreatedUtc);
public record NotificationDto(Guid Id, string Title, string Message, NotificationType Type, bool IsRead, DateTime CreatedUtc);
public record AuditLogDto(Guid Id, string Action, string EntityType, string EntityId, string Details, string CorrelationId, DateTime CreatedUtc);
public record FeatureFlagDto(Guid Id, string Key, bool IsEnabled, string Description);
public record UpdateFeatureFlagRequest(bool IsEnabled, string Description);
public record AdminDashboardDto(int TotalUsers, int ActiveWallets, int PendingReviews, int OpenTickets, decimal CompletedAmountToday, int NotificationsPending);
