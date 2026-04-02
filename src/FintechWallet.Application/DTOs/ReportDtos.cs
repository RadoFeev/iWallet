namespace FintechWallet.Application.DTOs;

public record SummaryReportQuery(DateTime? FromUtc, DateTime? ToUtc);
public record SummaryReportDto(int CompletedCount, int FailedCount, int UnderReviewCount, decimal CompletedAmount, decimal FailedAmount, int OpenSupportTickets, int FlaggedTransactions);
public record CsvExportDto(string FileName, string ContentType, byte[] Content);
