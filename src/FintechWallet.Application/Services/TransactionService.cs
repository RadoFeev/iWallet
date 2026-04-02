using FintechWallet.Application.Abstractions;
using FintechWallet.Application.DTOs;
using FintechWallet.Application.Models;
using FintechWallet.Application.Options;
using FintechWallet.Domain.Entities;
using FintechWallet.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FintechWallet.Application.Services;

public class TransactionService(
    IAppDbContext dbContext,
    IOptions<FraudOptions> fraudOptions,
    ILogger<TransactionService> logger)
{
    public async Task<ApiResult<TransactionDto>> DepositAsync(Guid userId, DepositRequest request, CancellationToken cancellationToken)
    {
        var idempotent = await GetIdempotentResponseAsync<TransactionDto>(userId, "deposit", request.IdempotencyKey, cancellationToken);
        if (idempotent is not null)
        {
            return ApiResult<TransactionDto>.Ok(idempotent, "Idempotent replay.");
        }

        var wallet = await dbContext.Wallets.FirstAsync(x => x.Id == request.WalletId && x.UserAccountId == userId, cancellationToken);
        wallet.Deposit(request.Amount);

        var transaction = new WalletTransaction
        {
            WalletId = wallet.Id,
            Amount = request.Amount,
            Currency = wallet.Currency,
            Description = request.Description,
            Reference = GenerateReference(TransactionType.Deposit),
            Type = TransactionType.Deposit,
            Status = TransactionStatus.Completed,
            IdempotencyKey = request.IdempotencyKey
        };

        dbContext.Transactions.Add(transaction);
        await dbContext.SaveChangesAsync(cancellationToken);

        var dto = ToDto(transaction);
        await SaveIdempotentResponseAsync(userId, "deposit", request.IdempotencyKey, dto, cancellationToken);
        return ApiResult<TransactionDto>.Ok(dto, "Deposit completed.");
    }

    public async Task<ApiResult<TransactionDto>> WithdrawAsync(Guid userId, WithdrawRequest request, CancellationToken cancellationToken)
    {
        var wallet = await dbContext.Wallets.Include(x => x.UserAccount).FirstAsync(x => x.Id == request.WalletId && x.UserAccountId == userId, cancellationToken);
        var withdrawalsToday = await dbContext.Transactions
            .Where(x => x.WalletId == wallet.Id && x.Type == TransactionType.Withdrawal && x.Status == TransactionStatus.Completed && x.CreatedUtc >= DateTime.UtcNow.Date)
            .SumAsync(x => x.Amount, cancellationToken);

        if (withdrawalsToday + request.Amount > wallet.UserAccount!.DailyWithdrawalLimit)
        {
            return ApiResult<TransactionDto>.Fail("transactions.daily_limit_exceeded", "Daily withdrawal limit exceeded.");
        }

        try
        {
            wallet.Withdraw(request.Amount);
        }
        catch (InvalidOperationException ex)
        {
            return ApiResult<TransactionDto>.Fail("transactions.withdrawal_invalid", ex.Message);
        }

        var transaction = new WalletTransaction
        {
            WalletId = wallet.Id,
            Amount = request.Amount,
            Currency = wallet.Currency,
            Description = request.Description,
            Reference = GenerateReference(TransactionType.Withdrawal),
            Type = TransactionType.Withdrawal,
            Status = TransactionStatus.Completed
        };

        dbContext.Transactions.Add(transaction);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResult<TransactionDto>.Ok(ToDto(transaction), "Withdrawal completed.");
    }

    public async Task<ApiResult<TransactionDto>> TransferAsync(Guid userId, TransferRequest request, CancellationToken cancellationToken)
    {
        var idempotent = await GetIdempotentResponseAsync<TransactionDto>(userId, "transfer", request.IdempotencyKey, cancellationToken);
        if (idempotent is not null)
        {
            return ApiResult<TransactionDto>.Ok(idempotent, "Idempotent replay.");
        }

        var sourceWallet = await dbContext.Wallets.Include(x => x.UserAccount).FirstAsync(x => x.Id == request.SourceWalletId && x.UserAccountId == userId, cancellationToken);
        var destinationWallet = await dbContext.Wallets.FirstAsync(x => x.Id == request.DestinationWalletId, cancellationToken);

        if (!string.Equals(sourceWallet.Currency, destinationWallet.Currency, StringComparison.OrdinalIgnoreCase))
        {
            return ApiResult<TransactionDto>.Fail("transactions.currency_mismatch", "Transfers require matching wallet currencies.");
        }

        var todayTransfers = await dbContext.Transactions
            .Where(x => x.WalletId == sourceWallet.Id && x.Type == TransactionType.Transfer && x.Status == TransactionStatus.Completed && x.CreatedUtc >= DateTime.UtcNow.Date)
            .SumAsync(x => x.Amount, cancellationToken);

        if (todayTransfers + request.Amount > sourceWallet.UserAccount!.DailyTransferLimit)
        {
            return ApiResult<TransactionDto>.Fail("transactions.daily_limit_exceeded", "Daily transfer limit exceeded.");
        }

        var transaction = new WalletTransaction
        {
            WalletId = sourceWallet.Id,
            DestinationWalletId = destinationWallet.Id,
            Amount = request.Amount,
            Currency = sourceWallet.Currency,
            Description = request.Description,
            Reference = GenerateReference(TransactionType.Transfer),
            Type = TransactionType.Transfer,
            IdempotencyKey = request.IdempotencyKey
        };

        try
        {
            sourceWallet.Withdraw(request.Amount);
            destinationWallet.Deposit(request.Amount);
        }
        catch (InvalidOperationException ex)
        {
            transaction.MarkFailed(ex.Message);
            dbContext.Transactions.Add(transaction);
            await dbContext.SaveChangesAsync(cancellationToken);
            return ApiResult<TransactionDto>.Fail("transactions.transfer_invalid", ex.Message);
        }

        var rule = await EvaluateForReviewAsync(sourceWallet.Id, request.Amount, cancellationToken);
        if (rule.ShouldReview)
        {
            sourceWallet.MarkPendingReview();
            transaction.MarkUnderReview();
            dbContext.FraudReviews.Add(new FraudReview
            {
                WalletTransaction = transaction,
                RiskScore = rule.RiskScore,
                Reason = rule.Reason
            });
        }
        else
        {
            transaction.MarkCompleted();
        }

        dbContext.Transactions.Add(transaction);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Transfer {Reference} processed with status {Status}", transaction.Reference, transaction.Status);

        var dto = ToDto(transaction);
        await SaveIdempotentResponseAsync(userId, "transfer", request.IdempotencyKey, dto, cancellationToken);
        return ApiResult<TransactionDto>.Ok(dto, "Transfer submitted.");
    }

    public async Task<PagedResult<TransactionDto>> SearchAsync(TransactionQuery query, CancellationToken cancellationToken)
    {
        var source = dbContext.Transactions.AsQueryable();
        if (query.WalletId.HasValue)
        {
            source = source.Where(x => x.WalletId == query.WalletId.Value);
        }

        if (query.Status.HasValue)
        {
            source = source.Where(x => x.Status == query.Status.Value);
        }

        if (query.Type.HasValue)
        {
            source = source.Where(x => x.Type == query.Type.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            source = source.Where(x => x.Reference.Contains(query.Search) || x.Description.Contains(query.Search));
        }

        source = query.Desc ? source.OrderByDescending(x => x.CreatedUtc) : source.OrderBy(x => x.CreatedUtc);
        var total = await source.CountAsync(cancellationToken);
        var items = await source.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync(cancellationToken);
        return new PagedResult<TransactionDto>
        {
            Items = items.Select(ToDto).ToArray(),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = total
        };
    }

    public async Task<TransactionDto?> GetTransactionAsync(Guid id, CancellationToken cancellationToken)
    {
        var transaction = await dbContext.Transactions.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return transaction is null ? null : ToDto(transaction);
    }

    private async Task<(bool ShouldReview, decimal RiskScore, string Reason)> EvaluateForReviewAsync(Guid walletId, decimal amount, CancellationToken cancellationToken)
    {
        var options = fraudOptions.Value;
        var transfersInLastHour = await dbContext.Transactions.CountAsync(
            x => x.WalletId == walletId && x.Type == TransactionType.Transfer && x.CreatedUtc >= DateTime.UtcNow.AddHours(-1),
            cancellationToken);

        if (amount >= options.HighRiskAmount)
        {
            return (true, 95m, "Transfer exceeds high risk threshold.");
        }

        if (amount >= options.ReviewThresholdAmount || transfersInLastHour >= options.MaxTransfersPerHour)
        {
            return (true, 70m, "Transfer triggered configurable review threshold.");
        }

        return (false, 0m, string.Empty);
    }

    private async Task<T?> GetIdempotentResponseAsync<T>(Guid userId, string scope, string idempotencyKey, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return default;
        }

        var entry = await dbContext.IdempotencyRequests.FirstOrDefaultAsync(
            x => x.UserAccountId == userId && x.Scope == scope && x.Key == idempotencyKey,
            cancellationToken);

        return entry is null ? default : System.Text.Json.JsonSerializer.Deserialize<T>(entry.ResponseJson);
    }

    private async Task SaveIdempotentResponseAsync<T>(Guid userId, string scope, string idempotencyKey, T response, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return;
        }

        dbContext.IdempotencyRequests.Add(new IdempotencyRequest
        {
            UserAccountId = userId,
            Scope = scope,
            Key = idempotencyKey,
            PayloadHash = idempotencyKey,
            ResponseJson = System.Text.Json.JsonSerializer.Serialize(response)
        });
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static string GenerateReference(TransactionType type) => $"{type.ToString()[..3].ToUpperInvariant()}-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}";

    public static TransactionDto ToDto(WalletTransaction transaction) =>
        new(transaction.Id, transaction.WalletId, transaction.DestinationWalletId, transaction.Amount, transaction.Currency, transaction.Type, transaction.Status, transaction.Reference, transaction.Description, transaction.IsFlaggedForReview, transaction.FailureReason, transaction.CreatedUtc);
}
