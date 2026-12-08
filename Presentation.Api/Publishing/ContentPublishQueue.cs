using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SinaHM.Data;
using SinaHM.Data.Publishing;

namespace SinaHM.Presentation.Api.Publishing;

public sealed class ContentPublishQueue(
    SinaHMDbContext context,
    GitHubContentDispatch dispatch,
    IOptions<ContentPublishingOptions> options,
    TimeProvider clock)
{
    public async Task<bool> PublishPendingAsync(CancellationToken cancellationToken)
    {
        if (!options.Value.Enabled) return false;
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        // Multiple API replicas may poll; only one dispatches a batch at a time.
        var ownsLock = await context.Database.SqlQueryRaw<bool>(
            "SELECT pg_try_advisory_xact_lock(584002347002) AS \"Value\"").SingleAsync(cancellationToken);
        if (!ownsLock) return false;

        var latestChange = await context.ContentPublishedEvents
            .MaxAsync(e => (DateTimeOffset?)e.CreatedAtUtc, cancellationToken);
        if (latestChange is null || latestChange > clock.GetUtcNow().AddSeconds(-options.Value.QuietPeriodSeconds))
            return false;

        var ids = await context.ContentPublishedEvents.OrderBy(e => e.Id)
            .Select(e => e.Id).Take(1000).ToArrayAsync(cancellationToken);
        if (ids.Length == 0) return false;
        await dispatch.SendAsync(ids[^1], cancellationToken);
        // Changes arriving during dispatch keep their own event for the next run.
        await context.ContentPublishedEvents.Where(e => ids.Contains(e.Id)).ExecuteDeleteAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }
}
