using FintechWallet.Application.Abstractions;
using FintechWallet.Application.DTOs;
using FintechWallet.Application.Models;
using FintechWallet.Domain.Entities;
using FintechWallet.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FintechWallet.Application.Services;

public class NotificationService(IAppDbContext dbContext)
{
    public async Task<List<NotificationDto>> GetForUserAsync(Guid userId, CancellationToken cancellationToken) =>
        await dbContext.Notifications.Where(x => x.UserAccountId == userId)
            .OrderByDescending(x => x.CreatedUtc)
            .Select(x => new NotificationDto(x.Id, x.Title, x.Message, x.Type, x.IsRead, x.CreatedUtc))
            .ToListAsync(cancellationToken);

    public async Task<ApiResult<bool>> MarkReadAsync(Guid id, CancellationToken cancellationToken)
    {
        var notification = await dbContext.Notifications.FirstAsync(x => x.Id == id, cancellationToken);
        notification.IsRead = true;
        notification.Touch();
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResult<bool>.Ok(true, "Notification marked as read.");
    }
}

public class SupportTicketService(IAppDbContext dbContext)
{
    public async Task<SupportTicketDto> CreateAsync(Guid userId, CreateSupportTicketRequest request, CancellationToken cancellationToken)
    {
        var ticket = new SupportTicket
        {
            UserAccountId = userId,
            Subject = request.Subject,
            Description = request.Description,
            Priority = request.Priority
        };
        dbContext.SupportTickets.Add(ticket);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToDto(ticket);
    }

    public async Task<List<SupportTicketDto>> ListAsync(CancellationToken cancellationToken) =>
        await dbContext.SupportTickets.OrderByDescending(x => x.CreatedUtc).Select(x => ToDto(x)).ToListAsync(cancellationToken);

    public async Task<SupportTicketDto?> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await dbContext.SupportTickets.Where(x => x.Id == id).Select(x => ToDto(x)).FirstOrDefaultAsync(cancellationToken);

    public async Task<ApiResult<bool>> UpdateStatusAsync(Guid id, UpdateSupportTicketStatusRequest request, CancellationToken cancellationToken)
    {
        var ticket = await dbContext.SupportTickets.FirstAsync(x => x.Id == id, cancellationToken);
        ticket.Status = request.Status;
        ticket.AssignedToUserId = request.AssignedToUserId;
        ticket.Touch();
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResult<bool>.Ok(true, "Ticket updated.");
    }

    public async Task<SupportTicketNoteDto> AddNoteAsync(Guid ticketId, Guid userId, AddSupportTicketNoteRequest request, CancellationToken cancellationToken)
    {
        var note = new SupportTicketNote
        {
            SupportTicketId = ticketId,
            UserAccountId = userId,
            Body = request.Body,
            IsInternal = request.IsInternal
        };
        dbContext.SupportTicketNotes.Add(note);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new SupportTicketNoteDto(note.Id, note.UserAccountId, note.Body, note.IsInternal, note.CreatedUtc);
    }

    public async Task<List<SupportTicketNoteDto>> GetNotesAsync(Guid ticketId, CancellationToken cancellationToken) =>
        await dbContext.SupportTicketNotes.Where(x => x.SupportTicketId == ticketId)
            .OrderBy(x => x.CreatedUtc)
            .Select(x => new SupportTicketNoteDto(x.Id, x.UserAccountId, x.Body, x.IsInternal, x.CreatedUtc))
            .ToListAsync(cancellationToken);

    private static SupportTicketDto ToDto(SupportTicket ticket) =>
        new(ticket.Id, ticket.Subject, ticket.Description, ticket.Status, ticket.Priority, ticket.UserAccountId, ticket.AssignedToUserId, ticket.CreatedUtc);
}

public class AdminService(IAppDbContext dbContext)
{
    public async Task<AdminDashboardDto> GetDashboardAsync(CancellationToken cancellationToken) =>
        new(
            await dbContext.Users.CountAsync(cancellationToken),
            await dbContext.Wallets.CountAsync(x => x.Status == WalletStatus.Active, cancellationToken),
            await dbContext.FraudReviews.CountAsync(x => x.Decision == FraudDecision.None, cancellationToken),
            await dbContext.SupportTickets.CountAsync(x => x.Status != SupportTicketStatus.Closed, cancellationToken),
            await dbContext.Transactions.Where(x => x.Status == TransactionStatus.Completed && x.CreatedUtc >= DateTime.UtcNow.Date).SumAsync(x => x.Amount, cancellationToken),
            await dbContext.Notifications.CountAsync(x => !x.IsRead, cancellationToken));

    public async Task<List<FraudReviewDto>> GetFraudQueueAsync(CancellationToken cancellationToken) =>
        await dbContext.FraudReviews.OrderByDescending(x => x.CreatedUtc)
            .Select(x => new FraudReviewDto(x.Id, x.WalletTransactionId, x.RiskScore, x.Reason, x.Decision, x.AuditNotes, x.CreatedUtc))
            .ToListAsync(cancellationToken);

    public async Task<ApiResult<bool>> DecideFraudReviewAsync(Guid adminUserId, FraudReviewDecisionRequest request, CancellationToken cancellationToken)
    {
        var review = await dbContext.FraudReviews.Include(x => x.WalletTransaction).ThenInclude(x => x!.Wallet).FirstAsync(x => x.Id == request.ReviewId, cancellationToken);
        review.Decision = request.Decision;
        review.AuditNotes = request.AuditNotes;
        review.ReviewedByUserId = adminUserId;
        review.ReviewedUtc = DateTime.UtcNow;
        review.Touch();

        if (review.WalletTransaction is not null)
        {
            if (request.Decision == FraudDecision.Approved)
            {
                review.WalletTransaction.MarkCompleted();
                review.WalletTransaction.Wallet?.Unfreeze();
            }
            else if (request.Decision == FraudDecision.Rejected)
            {
                review.WalletTransaction.MarkRejected("Rejected during fraud review.");
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResult<bool>.Ok(true, "Fraud review decision recorded.");
    }

    public async Task<List<AuditLogDto>> GetAuditLogsAsync(CancellationToken cancellationToken) =>
        await dbContext.AuditLogs.OrderByDescending(x => x.CreatedUtc)
            .Select(x => new AuditLogDto(x.Id, x.Action, x.EntityType, x.EntityId, x.Details, x.CorrelationId, x.CreatedUtc))
            .ToListAsync(cancellationToken);

    public async Task<List<FeatureFlagDto>> GetFeatureFlagsAsync(CancellationToken cancellationToken) =>
        await dbContext.FeatureFlags.OrderBy(x => x.Key).Select(x => new FeatureFlagDto(x.Id, x.Key, x.IsEnabled, x.Description)).ToListAsync(cancellationToken);

    public async Task<ApiResult<bool>> UpdateFeatureFlagAsync(Guid id, UpdateFeatureFlagRequest request, CancellationToken cancellationToken)
    {
        var featureFlag = await dbContext.FeatureFlags.FirstAsync(x => x.Id == id, cancellationToken);
        featureFlag.IsEnabled = request.IsEnabled;
        featureFlag.Description = request.Description;
        featureFlag.Touch();
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResult<bool>.Ok(true, "Feature flag updated.");
    }
}

public class ReportingService(IAppDbContext dbContext)
{
    public async Task<SummaryReportDto> GetSummaryAsync(SummaryReportQuery query, CancellationToken cancellationToken)
    {
        var from = query.FromUtc ?? DateTime.UtcNow.AddDays(-30);
        var to = query.ToUtc ?? DateTime.UtcNow;
        var source = dbContext.Transactions.Where(x => x.CreatedUtc >= from && x.CreatedUtc <= to);
        return new SummaryReportDto(
            await source.CountAsync(x => x.Status == TransactionStatus.Completed, cancellationToken),
            await source.CountAsync(x => x.Status == TransactionStatus.Failed, cancellationToken),
            await source.CountAsync(x => x.Status == TransactionStatus.UnderReview, cancellationToken),
            await source.Where(x => x.Status == TransactionStatus.Completed).SumAsync(x => x.Amount, cancellationToken),
            await source.Where(x => x.Status == TransactionStatus.Failed).SumAsync(x => x.Amount, cancellationToken),
            await dbContext.SupportTickets.CountAsync(x => x.Status != SupportTicketStatus.Closed, cancellationToken),
            await source.CountAsync(x => x.IsFlaggedForReview, cancellationToken));
    }

    public async Task<CsvExportDto> ExportTransactionsAsync(SummaryReportQuery query, CancellationToken cancellationToken)
    {
        var from = query.FromUtc ?? DateTime.UtcNow.AddDays(-30);
        var to = query.ToUtc ?? DateTime.UtcNow;
        var transactions = await dbContext.Transactions
            .Where(x => x.CreatedUtc >= from && x.CreatedUtc <= to)
            .OrderByDescending(x => x.CreatedUtc)
            .ToListAsync(cancellationToken);

        var lines = new List<string> { "Reference,WalletId,DestinationWalletId,Amount,Currency,Type,Status,CreatedUtc" };
        lines.AddRange(transactions.Select(x => $"{x.Reference},{x.WalletId},{x.DestinationWalletId},{x.Amount},{x.Currency},{x.Type},{x.Status},{x.CreatedUtc:O}"));
        return new CsvExportDto($"transactions-{DateTime.UtcNow:yyyyMMddHHmmss}.csv", "text/csv", System.Text.Encoding.UTF8.GetBytes(string.Join(Environment.NewLine, lines)));
    }
}
