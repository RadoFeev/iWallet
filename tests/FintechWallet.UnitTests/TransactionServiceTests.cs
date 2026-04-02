using FintechWallet.Application.DTOs;
using FintechWallet.Application.Options;
using FintechWallet.Application.Services;
using FintechWallet.Domain.Entities;
using FintechWallet.Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace FintechWallet.UnitTests;

public class TransactionServiceTests
{
    [Fact]
    public async Task DepositAsync_CreatesCompletedTransaction()
    {
        await using var db = TestDbFactory.CreateContext();
        var user = SeedUserAndWallet(db, 1000m, "USD");
        var service = CreateService(db);

        var result = await service.DepositAsync(user.Id, new DepositRequest(user.WalletId, 200m, "Funding", "idem-001"), CancellationToken.None);

        result.Success.Should().BeTrue();
        db.Transactions.Single().Status.Should().Be(TransactionStatus.Completed);
    }

    [Fact]
    public async Task DepositAsync_ReplaysIdempotency()
    {
        await using var db = TestDbFactory.CreateContext();
        var user = SeedUserAndWallet(db, 1000m, "USD");
        var service = CreateService(db);

        var first = await service.DepositAsync(user.Id, new DepositRequest(user.WalletId, 200m, "Funding", "idem-001"), CancellationToken.None);
        var second = await service.DepositAsync(user.Id, new DepositRequest(user.WalletId, 200m, "Funding", "idem-001"), CancellationToken.None);

        first.Data!.Reference.Should().Be(second.Data!.Reference);
    }

    [Theory]
    [InlineData(1000, 100, true)]
    [InlineData(1000, 999.99, true)]
    [InlineData(1000, 1000, true)]
    [InlineData(1000, 1000.01, false)]
    [InlineData(1000, 1500, false)]
    [InlineData(1000, 0, false)]
    [InlineData(1000, -1, false)]
    [InlineData(250, 249.99, true)]
    [InlineData(250, 251, false)]
    [InlineData(50, 25, true)]
    public async Task WithdrawAsync_CoversBalanceMatrix(decimal balance, decimal amount, bool shouldSucceed)
    {
        await using var db = TestDbFactory.CreateContext();
        var user = SeedUserAndWallet(db, balance, "USD");
        var service = CreateService(db);

        var result = await service.WithdrawAsync(user.Id, new WithdrawRequest(user.WalletId, amount, "Cash out"), CancellationToken.None);

        result.Success.Should().Be(shouldSucceed);
    }

    [Theory]
    [InlineData(1000, 100, "USD", "USD", true)]
    [InlineData(1000, 500, "USD", "USD", true)]
    [InlineData(1000, 999.99, "USD", "USD", true)]
    [InlineData(1000, 1000.01, "USD", "USD", false)]
    [InlineData(1000, 100, "USD", "EUR", false)]
    [InlineData(1000, 8000, "USD", "USD", false)]
    [InlineData(1000, 3000, "USD", "USD", false)]
    [InlineData(9000, 7600, "USD", "USD", false)]
    [InlineData(9000, 2000, "USD", "USD", true)]
    [InlineData(9000, 0, "USD", "USD", false)]
    public async Task TransferAsync_CoversBusinessRuleMatrix(decimal balance, decimal amount, string sourceCurrency, string destinationCurrency, bool shouldSucceed)
    {
        await using var db = TestDbFactory.CreateContext();
        var user = SeedUserAndWallet(db, balance, sourceCurrency);
        var destinationWallet = new Wallet { UserAccountId = Guid.NewGuid(), Name = "Destination", Currency = destinationCurrency, WalletNumber = Guid.NewGuid().ToString("N")[..10] };
        if (destinationCurrency == sourceCurrency) destinationWallet.Deposit(50m);
        db.Wallets.Add(destinationWallet);
        await db.SaveChangesAsync();

        var service = CreateService(db);
        var result = await service.TransferAsync(user.Id, new TransferRequest(user.WalletId, destinationWallet.Id, amount, "Move funds", Guid.NewGuid().ToString("N")), CancellationToken.None);

        result.Success.Should().Be(shouldSucceed);
    }

    [Fact]
    public async Task TransferAsync_HighRiskAmount_GoesUnderReview()
    {
        await using var db = TestDbFactory.CreateContext();
        var user = SeedUserAndWallet(db, 9000m, "USD");
        var destinationWallet = new Wallet { UserAccountId = Guid.NewGuid(), Name = "Destination", Currency = "USD", WalletNumber = Guid.NewGuid().ToString("N")[..10] };
        destinationWallet.Deposit(100m);
        db.Wallets.Add(destinationWallet);
        await db.SaveChangesAsync();
        var wallet = await db.Wallets.FirstAsync(x => x.Id == user.WalletId);
        var owner = await db.Users.FirstAsync(x => x.Id == user.Id);
        owner.DailyTransferLimit = 20_000m;
        await db.SaveChangesAsync();

        var service = CreateService(db);
        var result = await service.TransferAsync(user.Id, new TransferRequest(user.WalletId, destinationWallet.Id, 7600m, "Move funds", "idem-high-risk"), CancellationToken.None);

        result.Data!.Status.Should().Be(TransactionStatus.UnderReview);
        db.FraudReviews.Should().ContainSingle();
    }

    private static TransactionService CreateService(FintechWallet.Infrastructure.Data.AppDbContext db)
        => new(db, Options.Create(new FraudOptions()), NullLogger<TransactionService>.Instance);

    private static (Guid Id, Guid WalletId) SeedUserAndWallet(FintechWallet.Infrastructure.Data.AppDbContext db, decimal balance, string currency)
    {
        var user = new UserAccount { Email = $"{Guid.NewGuid():N}@test.com", PasswordHash = "hash", DailyTransferLimit = 2500m, DailyWithdrawalLimit = 2500m };
        user.Roles.Add(new UserRole { Role = RoleType.Customer });
        var wallet = new Wallet { UserAccountId = user.Id, Name = "Primary", Currency = currency, WalletNumber = Guid.NewGuid().ToString("N")[..12] };
        if (balance > 0) wallet.Deposit(balance);
        db.Users.Add(user);
        db.Wallets.Add(wallet);
        db.SaveChanges();
        return (user.Id, wallet.Id);
    }
}
