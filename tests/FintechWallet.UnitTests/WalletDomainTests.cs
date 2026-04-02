using FintechWallet.Domain.Entities;
using FintechWallet.Domain.Enums;
using FluentAssertions;

namespace FintechWallet.UnitTests;

public class WalletDomainTests
{
    [Fact]
    public void Deposit_IncreasesBalance()
    {
        var wallet = new Wallet { Name = "Primary", Currency = "USD", WalletNumber = "WL-1" };
        wallet.Deposit(100m);
        wallet.Balance.Should().Be(100m);
    }

    [Fact]
    public void Withdraw_DecreasesBalance()
    {
        var wallet = new Wallet { Name = "Primary", Currency = "USD", WalletNumber = "WL-1" };
        wallet.Deposit(200m);
        wallet.Withdraw(75m);
        wallet.Balance.Should().Be(125m);
    }

    [Fact]
    public void Withdraw_WithInsufficientFunds_Throws()
    {
        var wallet = new Wallet { Name = "Primary", Currency = "USD", WalletNumber = "WL-1" };
        var action = () => wallet.Withdraw(20m);
        action.Should().Throw<InvalidOperationException>().WithMessage("*Insufficient funds*");
    }

    [Fact]
    public void Freeze_ChangesStatus()
    {
        var wallet = new Wallet { Name = "Primary", Currency = "USD", WalletNumber = "WL-1" };
        wallet.Freeze();
        wallet.Status.Should().Be(WalletStatus.Frozen);
    }

    [Fact]
    public void Unfreeze_ChangesStatus()
    {
        var wallet = new Wallet { Name = "Primary", Currency = "USD", WalletNumber = "WL-1" };
        wallet.Freeze();
        wallet.Unfreeze();
        wallet.Status.Should().Be(WalletStatus.Active);
    }

    [Theory]
    [InlineData(WalletStatus.Frozen)]
    [InlineData(WalletStatus.Closed)]
    [InlineData(WalletStatus.PendingReview)]
    public void EnsureActive_Throws_ForUnavailableStatuses(WalletStatus status)
    {
        var wallet = new Wallet { Name = "Primary", Currency = "USD", WalletNumber = "WL-1" };
        if (status == WalletStatus.Frozen) wallet.Freeze();
        if (status == WalletStatus.PendingReview) wallet.MarkPendingReview();
        if (status == WalletStatus.Closed)
        {
            typeof(Wallet).GetProperty(nameof(Wallet.Status))!.SetValue(wallet, WalletStatus.Closed);
        }

        var action = () => wallet.EnsureActive();
        action.Should().Throw<InvalidOperationException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-50)]
    public void Deposit_WithNonPositiveAmount_Throws(decimal amount)
    {
        var wallet = new Wallet { Name = "Primary", Currency = "USD", WalletNumber = "WL-1" };
        var action = () => wallet.Deposit(amount);
        action.Should().Throw<InvalidOperationException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-50)]
    public void Withdraw_WithNonPositiveAmount_Throws(decimal amount)
    {
        var wallet = new Wallet { Name = "Primary", Currency = "USD", WalletNumber = "WL-1" };
        wallet.Deposit(100m);
        var action = () => wallet.Withdraw(amount);
        action.Should().Throw<InvalidOperationException>();
    }
}
