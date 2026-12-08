using System.Text.RegularExpressions;
using SinaHM.Data.Publishing;

namespace SinaHM.Presentation.Api.Publishing;

public static class ContentPublishingSetup
{
    public static IServiceCollection AddContentPublishing(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ContentPublishingOptions>()
            .Bind(configuration.GetSection("ContentPublishing"))
            .Validate(o => !o.Enabled || Regex.IsMatch(o.Repository, @"\A[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+\z"), "ContentPublishing:Repository must be owner/repository.")
            .Validate(o => !o.Enabled || !string.IsNullOrWhiteSpace(o.GitHubToken), "ContentPublishing:GitHubToken is required when publishing is enabled.")
            .Validate(o => o.QuietPeriodSeconds is >= 1 and <= 3600, "ContentPublishing:QuietPeriodSeconds must be 1–3600.")
            .ValidateOnStart();
        services.AddHttpClient<GitHubContentDispatch>(client => client.Timeout = TimeSpan.FromSeconds(20))
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
        services.AddScoped<ContentPublishQueue>();
        services.AddHostedService<ContentPublishWorker>();
        return services;
    }
}
