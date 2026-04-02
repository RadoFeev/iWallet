using FintechWallet.Domain.Enums;

namespace FintechWallet.Application.DTOs;

public record DepositRequest(Guid WalletId, decimal Amount, string Description, string IdempotencyKey);
public record WithdrawRequest(Guid WalletId, decimal Amount, string Description);
public record TransferRequest(Guid SourceWalletId, Guid DestinationWalletId, decimal Amount, string Description, string IdempotencyKey);
public record TransactionDto(Guid Id, Guid WalletId, Guid? DestinationWalletId, decimal Amount, string Currency, TransactionType Type, TransactionStatus Status, string Reference, string Description, bool IsFlaggedForReview, string? FailureReason, DateTime CreatedUtc);
public record TransactionQuery(int Page = 1, int PageSize = 20, string? Search = null, TransactionStatus? Status = null, TransactionType? Type = null, Guid? WalletId = null, string? SortBy = "CreatedUtc", bool Desc = true);
