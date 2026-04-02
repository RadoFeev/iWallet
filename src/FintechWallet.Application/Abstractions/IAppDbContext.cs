using FintechWallet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FintechWallet.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<UserAccount> Users { get; }
    DbSet<UserRole> UserRoles { get; }
    DbSet<UserSession> UserSessions { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<Wallet> Wallets { get; }
    DbSet<Beneficiary> Beneficiaries { get; }
    DbSet<WalletTransaction> Transactions { get; }
    DbSet<FraudReview> FraudReviews { get; }
    DbSet<Notification> Notifications { get; }
    DbSet<SupportTicket> SupportTickets { get; }
    DbSet<SupportTicketNote> SupportTicketNotes { get; }
    DbSet<AuditLog> AuditLogs { get; }
    DbSet<FeatureFlag> FeatureFlags { get; }
    DbSet<IdempotencyRequest> IdempotencyRequests { get; }
    DbSet<DailyAccountSummary> DailyAccountSummaries { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
