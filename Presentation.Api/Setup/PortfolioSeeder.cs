using SinaHM.Data.Seeding;

namespace SinaHM.Presentation.Api.Setup;

internal static class PortfolioSeeder
{
    public static async Task SeedPortfolioAsync(this WebApplication app)
    {
        if (!app.Configuration.GetValue<bool>("ResumeSeed:Enabled"))
            return;

        await using var scope = app.Services.CreateAsyncScope();
        var seeder = scope.ServiceProvider.GetRequiredService<ResumeSeeder>();
        var seeded = await seeder.SeedAsync(app.Lifetime.ApplicationStopping);
        app.Logger.LogInformation(seeded
            ? "Created initial portfolio content from the owner's resume."
            : "Skipped resume seed because portfolio content already exists.");
    }
}
