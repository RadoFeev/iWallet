using FintechWallet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Quartz;

namespace FintechWallet.Infrastructure.Jobs;

public class DailySummaryJob(Data.AppDbContext dbContext, ILogger<DailySummaryJob> logger) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var summaryDate = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(-1));
        if (await dbContext.DailyAccountSummaries.AnyAsync(x => x.SummaryDate == summaryDate, context.CancellationToken))
        {
            return;
        }

        var dayStart = summaryDate.ToDateTime(TimeOnly.MinValue);
        var dayEnd = dayStart.AddDays(1);
        var transactions = dbContext.Transactions.Where(x => x.CreatedUtc >= dayStart && x.CreatedUtc < dayEnd);
        dbContext.DailyAccountSummaries.Add(new DailyAccountSummary
        {
            SummaryDate = summaryDate,
            TransactionCount = await transactions.CountAsync(context.CancellationToken),
            CompletedAmount = await transactions.Where(x => x.Status == Domain.Enums.TransactionStatus.Completed).SumAsync(x => x.Amount, context.CancellationToken),
            FailedAmount = await transactions.Where(x => x.Status == Domain.Enums.TransactionStatus.Failed).SumAsync(x => x.Amount, context.CancellationToken),
            FlaggedCount = await transactions.CountAsync(x => x.IsFlaggedForReview, context.CancellationToken)
        });
        await dbContext.SaveChangesAsync(context.CancellationToken);
        logger.LogInformation("Daily summary generated for {Date}", summaryDate);
    }
}

public class ArchiveJob(Data.AppDbContext dbContext, ILogger<ArchiveJob> logger) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var oldNotifications = await dbContext.Notifications
            .Where(x => x.IsRead && x.CreatedUtc < DateTime.UtcNow.AddMonths(-3))
            .ToListAsync(context.CancellationToken);

        foreach (var notification in oldNotifications)
        {
            notification.IsArchived = true;
            notification.Touch();
        }

        if (oldNotifications.Count > 0)
        {
            await dbContext.SaveChangesAsync(context.CancellationToken);
        }

        logger.LogInformation("Archive job processed {Count} notifications", oldNotifications.Count);
    }
}
