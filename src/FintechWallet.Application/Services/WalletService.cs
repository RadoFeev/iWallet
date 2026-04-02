using FintechWallet.Application.Abstractions;
using FintechWallet.Application.DTOs;
using FintechWallet.Application.Models;
using FintechWallet.Domain.Entities;
using FintechWallet.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FintechWallet.Application.Services;

public class WalletService(IAppDbContext dbContext)
{
    public async Task<WalletDto> CreateWalletAsync(Guid userId, CreateWalletRequest request, CancellationToken cancellationToken)
    {
        var wallet = new Wallet
        {
            UserAccountId = userId,
            Name = request.Name,
            Currency = request.Currency.ToUpperInvariant(),
            WalletNumber = $"WL-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(100000, 999999)}"
        };

        dbContext.Wallets.Add(wallet);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToDto(wallet);
    }

    public async Task<List<WalletDto>> GetWalletsAsync(Guid userId, CancellationToken cancellationToken) =>
        await dbContext.Wallets.Where(x => x.UserAccountId == userId && !x.IsArchived).Select(x => ToDto(x)).ToListAsync(cancellationToken);

    public async Task<WalletDto?> GetWalletAsync(Guid walletId, CancellationToken cancellationToken) =>
        await dbContext.Wallets.Where(x => x.Id == walletId).Select(x => ToDto(x)).FirstOrDefaultAsync(cancellationToken);

    public async Task<ApiResult<bool>> FreezeWalletAsync(Guid walletId, CancellationToken cancellationToken)
    {
        var wallet = await dbContext.Wallets.FirstAsync(x => x.Id == walletId, cancellationToken);
        wallet.Freeze();
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResult<bool>.Ok(true, "Wallet frozen.");
    }

    public async Task<ApiResult<bool>> UnfreezeWalletAsync(Guid walletId, CancellationToken cancellationToken)
    {
        var wallet = await dbContext.Wallets.FirstAsync(x => x.Id == walletId, cancellationToken);
        wallet.Unfreeze();
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResult<bool>.Ok(true, "Wallet active.");
    }

    public async Task<WalletActivitySummaryDto> GetActivitySummaryAsync(Guid walletId, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var transactions = dbContext.Transactions.Where(x => x.WalletId == walletId && x.CreatedUtc >= today);
        return new WalletActivitySummaryDto(
            walletId,
            await transactions.Where(x => x.Type == TransactionType.Deposit && x.Status == TransactionStatus.Completed).SumAsync(x => x.Amount, cancellationToken),
            await transactions.Where(x => x.Type != TransactionType.Deposit && x.Status == TransactionStatus.Completed).SumAsync(x => x.Amount, cancellationToken),
            await transactions.CountAsync(cancellationToken),
            await transactions.CountAsync(x => x.IsFlaggedForReview, cancellationToken));
    }

    public async Task<List<BeneficiaryDto>> GetBeneficiariesAsync(Guid walletId, CancellationToken cancellationToken) =>
        await dbContext.Beneficiaries.Where(x => x.WalletId == walletId && !x.IsArchived)
            .Select(x => new BeneficiaryDto(x.Id, x.RecipientWalletId, x.Alias, x.IsTrusted))
            .ToListAsync(cancellationToken);

    public async Task<BeneficiaryDto> AddBeneficiaryAsync(Guid walletId, BeneficiaryRequest request, CancellationToken cancellationToken)
    {
        var beneficiary = new Beneficiary
        {
            WalletId = walletId,
            RecipientWalletId = request.RecipientWalletId,
            Alias = request.Alias,
            IsTrusted = request.IsTrusted
        };
        dbContext.Beneficiaries.Add(beneficiary);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new BeneficiaryDto(beneficiary.Id, beneficiary.RecipientWalletId, beneficiary.Alias, beneficiary.IsTrusted);
    }

    public async Task<ApiResult<bool>> RemoveBeneficiaryAsync(Guid beneficiaryId, CancellationToken cancellationToken)
    {
        var beneficiary = await dbContext.Beneficiaries.FirstAsync(x => x.Id == beneficiaryId, cancellationToken);
        beneficiary.IsArchived = true;
        beneficiary.Touch();
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResult<bool>.Ok(true, "Beneficiary removed.");
    }

    private static WalletDto ToDto(Wallet wallet) => new(wallet.Id, wallet.Name, wallet.WalletNumber, wallet.Currency, wallet.Balance, wallet.Status);
}
