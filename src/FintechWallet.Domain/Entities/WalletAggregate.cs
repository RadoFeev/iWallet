using FintechWallet.Domain.Common;
using FintechWallet.Domain.Enums;

namespace FintechWallet.Domain.Entities;

public class Wallet : BaseEntity
{
    public Guid UserAccountId { get; set; }
    public UserAccount? UserAccount { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD";
    public decimal Balance { get; private set; }
    public WalletStatus Status { get; private set; } = WalletStatus.Active;
    public string WalletNumber { get; set; } = string.Empty;
    public bool AllowIncomingTransfers { get; set; } = true;
    public bool AllowOutgoingTransfers { get; set; } = true;
    public ICollection<Beneficiary> Beneficiaries { get; set; } = new List<Beneficiary>();

    public void Deposit(decimal amount)
    {
        EnsureActive();
        if (amount <= 0)
        {
            throw new InvalidOperationException("Deposit amount must be positive.");
        }

        Balance += amount;
        Touch();
    }

    public void Withdraw(decimal amount)
    {
        EnsureActive();
        if (amount <= 0)
        {
            throw new InvalidOperationException("Withdrawal amount must be positive.");
        }

        if (Balance < amount)
        {
            throw new InvalidOperationException("Insufficient funds.");
        }

        Balance -= amount;
        Touch();
    }

    public void Freeze()
    {
        Status = WalletStatus.Frozen;
        Touch();
    }

    public void Unfreeze()
    {
        Status = WalletStatus.Active;
        Touch();
    }

    public void MarkPendingReview()
    {
        Status = WalletStatus.PendingReview;
        Touch();
    }

    public void EnsureActive()
    {
        if (Status is WalletStatus.Frozen or WalletStatus.Closed or WalletStatus.PendingReview)
        {
            throw new InvalidOperationException("Wallet is not available for this action.");
        }
    }
}

public class Beneficiary : BaseEntity
{
    public Guid WalletId { get; set; }
    public Wallet? Wallet { get; set; }
    public Guid RecipientWalletId { get; set; }
    public string Alias { get; set; } = string.Empty;
    public bool IsTrusted { get; set; }
}
