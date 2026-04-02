using FintechWallet.Domain.Enums;

namespace FintechWallet.Application.DTOs;

public record CreateWalletRequest(string Name, string Currency);
public record WalletDto(Guid Id, string Name, string WalletNumber, string Currency, decimal Balance, WalletStatus Status);
public record WalletActivitySummaryDto(Guid WalletId, decimal IncomingToday, decimal OutgoingToday, int TransactionCountToday, int FlaggedCount);
public record WalletStatusChangeRequest(string Reason);
public record BeneficiaryRequest(Guid RecipientWalletId, string Alias, bool IsTrusted);
public record BeneficiaryDto(Guid Id, Guid RecipientWalletId, string Alias, bool IsTrusted);
