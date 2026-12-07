using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using SinaHM.Data;

namespace SinaHM.Presentation.Api.Setup;

internal static class ContainerSetup
{
    /// <summary>
    /// "ForwardedHeaders:Enabled" = true when the API runs behind the nginx container.
    /// Then the real client IP (X-Forwarded-For) is used, e.g. by the login rate limit.
    /// Only enable this when the API is NOT reachable directly, because any proxy is trusted.
    /// </summary>
    public static IServiceCollection AddProxySupport(this IServiceCollection services, IConfiguration configuration)
    {
        if (!configuration.GetValue<bool>("ForwardedHeaders:Enabled"))
            return services;

        return services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });
    }

    public static WebApplication UseProxySupport(this WebApplication app)
    {
        if (app.Configuration.GetValue<bool>("ForwardedHeaders:Enabled"))
            app.UseForwardedHeaders();
        return app;
    }

    /// <summary>"Database:MigrateOnStartup" = true applies pending EF Core migrations when the API starts.</summary>
    public static async Task MigrateDatabaseAsync(this WebApplication app)
    {
        if (!app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
            return;

        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SinaHMDbContext>();
        await db.Database.MigrateAsync();
        app.Logger.LogInformation("Database migrations applied.");
    }
}
