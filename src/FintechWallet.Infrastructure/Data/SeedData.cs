using FintechWallet.Application.Abstractions;
using FintechWallet.Domain.Entities;
using FintechWallet.Domain.Enums;

namespace FintechWallet.Infrastructure.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext dbContext, IPasswordService passwordService, CancellationToken cancellationToken = default)
    {
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);
        if (dbContext.Users.Any())
        {
            return;
        }

        var customer = new UserAccount
        {
            Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
            Email = "customer@fintechwallet.local",
            PasswordHash = passwordService.HashPassword("Customer123!"),
            FirstName = "Olivia",
            LastName = "Carter",
            PhoneNumber = "+15550000001",
            Roles = [new UserRole { Role = RoleType.Customer }]
        };

        var admin = new UserAccount
        {
            Id = Guid.Parse("20000000-0000-0000-0000-000000000002"),
            Email = "admin@fintechwallet.local",
            PasswordHash = passwordService.HashPassword("Admin123!"),
            FirstName = "Marcus",
            LastName = "Reed",
            PhoneNumber = "+15550000002",
            Roles = [new UserRole { Role = RoleType.Admin }]
        };

        var support = new UserAccount
        {
            Id = Guid.Parse("20000000-0000-0000-0000-000000000003"),
            Email = "support@fintechwallet.local",
            PasswordHash = passwordService.HashPassword("Support123!"),
            FirstName = "Ava",
            LastName = "Lopez",
            PhoneNumber = "+15550000003",
            Roles = [new UserRole { Role = RoleType.Support }]
        };

        var customerUsd = new Wallet
        {
            Id = Guid.Parse("30000000-0000-0000-0000-000000000001"),
            UserAccountId = customer.Id,
            Name = "Primary USD Wallet",
            Currency = "USD",
            WalletNumber = "WL-DEMO-USD-001",
            AllowIncomingTransfers = true,
            AllowOutgoingTransfers = true
        };
        customerUsd.Deposit(4250m);

        var customerEur = new Wallet
        {
            Id = Guid.Parse("30000000-0000-0000-0000-000000000002"),
            UserAccountId = customer.Id,
            Name = "Travel EUR Wallet",
            Currency = "EUR",
            WalletNumber = "WL-DEMO-EUR-001"
        };
        customerEur.Deposit(960m);

        var adminOpsWallet = new Wallet
        {
            Id = Guid.Parse("30000000-0000-0000-0000-000000000003"),
            UserAccountId = admin.Id,
            Name = "Treasury Wallet",
            Currency = "USD",
            WalletNumber = "WL-DEMO-OPS-001"
        };
        adminOpsWallet.Deposit(15000m);

        var completed = new WalletTransaction
        {
            WalletId = customerUsd.Id,
            Amount = 500m,
            Currency = "USD",
            Type = TransactionType.Deposit,
            Status = TransactionStatus.Completed,
            Reference = "DEP-DEMO-001",
            Description = "Payroll funding"
        };

        var failed = new WalletTransaction
        {
            WalletId = customerUsd.Id,
            Amount = 1500m,
            Currency = "USD",
            Type = TransactionType.Withdrawal,
            Status = TransactionStatus.Failed,
            Reference = "WDR-DEMO-001",
            Description = "ATM withdrawal",
            FailureReason = "Network timeout"
        };

        var flagged = new WalletTransaction
        {
            WalletId = customerUsd.Id,
            DestinationWalletId = adminOpsWallet.Id,
            Amount = 7800m,
            Currency = "USD",
            Type = TransactionType.Transfer,
            Status = TransactionStatus.UnderReview,
            Reference = "TRF-DEMO-001",
            Description = "Large transfer",
            IsFlaggedForReview = true
        };

        dbContext.Users.AddRange(customer, admin, support);
        dbContext.Wallets.AddRange(customerUsd, customerEur, adminOpsWallet);
        dbContext.Transactions.AddRange(completed, failed, flagged);
        dbContext.FraudReviews.Add(new FraudReview
        {
            WalletTransactionId = flagged.Id,
            RiskScore = 92m,
            Reason = "Transfer exceeds demo threshold",
            AuditNotes = "Pending manual review"
        });
        dbContext.Notifications.AddRange(
            new Notification { UserAccountId = customer.Id, Title = "Transfer under review", Message = "Your transfer TRF-DEMO-001 is pending a risk review.", Type = NotificationType.Warning },
            new Notification { UserAccountId = customer.Id, Title = "Deposit completed", Message = "Deposit DEP-DEMO-001 completed successfully.", Type = NotificationType.Success },
            new Notification { UserAccountId = admin.Id, Title = "Manual review queue", Message = "There is 1 transaction awaiting fraud review.", Type = NotificationType.Info });
        dbContext.SupportTickets.Add(new SupportTicket
        {
            UserAccountId = customer.Id,
            Subject = "Card transfer not settled",
            Description = "A recent transfer is still pending and I need status details.",
            Priority = SupportTicketPriority.High,
            AssignedToUserId = support.Id,
            Status = SupportTicketStatus.InProgress
        });
        dbContext.AuditLogs.Add(new AuditLog
        {
            UserAccountId = admin.Id,
            Action = "SeedDataCreated",
            EntityType = "Platform",
            EntityId = "bootstrap",
            Details = "Demo data initialized",
            CorrelationId = "seed-bootstrap"
        });

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
