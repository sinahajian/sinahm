using Microsoft.Extensions.Options;
using SinaHM.Data.Publishing;

namespace SinaHM.Presentation.Api.Publishing;

internal sealed class ContentPublishWorker(
    IServiceScopeFactory scopes,
    IOptions<ContentPublishingOptions> options,
    ILogger<ContentPublishWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Value.Enabled) return;
        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = TimeSpan.FromSeconds(10);
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                if (await scope.ServiceProvider.GetRequiredService<ContentPublishQueue>().PublishPendingAsync(stoppingToken))
                    logger.LogInformation("Published a content-change batch to GitHub Actions.");
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception exception)
            {
                logger.LogWarning("Content publish failed ({FailureType}); queued changes will retry in 60 seconds.", exception.GetType().Name);
                delay = TimeSpan.FromSeconds(60);
            }
            try { await Task.Delay(delay, stoppingToken); }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
        }
    }
}
