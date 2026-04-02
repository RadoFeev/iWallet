using FintechWallet.Application.Abstractions;
using FintechWallet.Domain.Entities;
using FintechWallet.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FintechWallet.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<UserAccount> Users => Set<UserAccount>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Beneficiary> Beneficiaries => Set<Beneficiary>();
    public DbSet<WalletTransaction> Transactions => Set<WalletTransaction>();
    public DbSet<FraudReview> FraudReviews => Set<FraudReview>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<SupportTicketNote> SupportTicketNotes => Set<SupportTicketNote>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<FeatureFlag> FeatureFlags => Set<FeatureFlag>();
    public DbSet<IdempotencyRequest> IdempotencyRequests => Set<IdempotencyRequest>();
    public DbSet<DailyAccountSummary> DailyAccountSummaries => Set<DailyAccountSummary>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.Email).HasMaxLength(200);
            entity.HasMany(x => x.Roles).WithOne(x => x.UserAccount).HasForeignKey(x => x.UserAccountId);
            entity.HasMany(x => x.Sessions).WithOne(x => x.UserAccount).HasForeignKey(x => x.UserAccountId);
            entity.HasMany(x => x.RefreshTokens).WithOne(x => x.UserAccount).HasForeignKey(x => x.UserAccountId);
        });

        modelBuilder.Entity<Wallet>(entity =>
        {
            entity.HasIndex(x => x.WalletNumber).IsUnique();
            entity.Property(x => x.Balance).HasPrecision(18, 2);
            entity.Property(x => x.Currency).HasMaxLength(3);
        });

        modelBuilder.Entity<WalletTransaction>(entity =>
        {
            entity.HasIndex(x => x.Reference).IsUnique();
            entity.Property(x => x.Amount).HasPrecision(18, 2);
        });

        modelBuilder.Entity<FraudReview>(entity =>
        {
            entity.Property(x => x.RiskScore).HasPrecision(10, 2);
        });

        modelBuilder.Entity<IdempotencyRequest>(entity =>
        {
            entity.HasIndex(x => new { x.UserAccountId, x.Scope, x.Key }).IsUnique();
        });

        modelBuilder.Entity<FeatureFlag>().HasData(
            new FeatureFlag { Id = Guid.Parse("10000000-0000-0000-0000-000000000001"), Key = "FraudReview", Description = "Enable fraud review queue", IsEnabled = true },
            new FeatureFlag { Id = Guid.Parse("10000000-0000-0000-0000-000000000002"), Key = "CsvExport", Description = "Enable CSV export reporting", IsEnabled = true });

        base.OnModelCreating(modelBuilder);
    }
}
