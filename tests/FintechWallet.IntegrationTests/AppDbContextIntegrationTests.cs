using FintechWallet.Domain.Entities;
using FintechWallet.Domain.Enums;
using FluentAssertions;

namespace FintechWallet.IntegrationTests;

public class AppDbContextIntegrationTests : IClassFixture<PostgresFixture>
{
    private readonly PostgresFixture _fixture;

    public AppDbContextIntegrationTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CanPersistUserAndWallet()
    {
        var user = new UserAccount { Email = $"{Guid.NewGuid():N}@int.test", PasswordHash = "hash" };
        var wallet = new Wallet { UserAccountId = user.Id, Name = "Primary", Currency = "USD", WalletNumber = Guid.NewGuid().ToString("N")[..12] };
        wallet.Deposit(100m);

        _fixture.DbContext.Users.Add(user);
        _fixture.DbContext.Wallets.Add(wallet);
        await _fixture.DbContext.SaveChangesAsync();

        _fixture.DbContext.Wallets.Should().Contain(x => x.WalletNumber == wallet.WalletNumber);
    }

    [Fact]
    public async Task CanPersistTransaction()
    {
        var wallet = new Wallet { UserAccountId = Guid.NewGuid(), Name = "Primary", Currency = "USD", WalletNumber = Guid.NewGuid().ToString("N")[..12] };
        wallet.Deposit(500m);
        _fixture.DbContext.Wallets.Add(wallet);
        await _fixture.DbContext.SaveChangesAsync();

        _fixture.DbContext.Transactions.Add(new WalletTransaction
        {
            WalletId = wallet.Id,
            Amount = 50m,
            Currency = "USD",
            Type = TransactionType.Deposit,
            Status = TransactionStatus.Completed,
            Reference = Guid.NewGuid().ToString("N"),
            Description = "Seed"
        });
        await _fixture.DbContext.SaveChangesAsync();

        _fixture.DbContext.Transactions.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData("FraudReview", true)]
    [InlineData("CsvExport", true)]
    public async Task FeatureFlags_CanBePersisted(string key, bool enabled)
    {
        _fixture.DbContext.FeatureFlags.Add(new FeatureFlag { Key = $"{key}-{Guid.NewGuid():N}", IsEnabled = enabled, Description = "integration" });
        await _fixture.DbContext.SaveChangesAsync();
        _fixture.DbContext.FeatureFlags.Should().Contain(x => x.IsEnabled == enabled);
    }
}
