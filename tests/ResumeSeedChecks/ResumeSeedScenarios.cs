using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SinaHM.Data.Seeding;
using SinaHM.Domain.Entities;

namespace SinaHM.ResumeSeedChecks;

internal static class ResumeSeedScenarios
{
    public static async Task CreatesTranslatedPortfolio(TestDatabase database)
    {
        await using var context = database.Open();
        context.Users.Add(new User { UserName = "existing-admin", HashedPassword = "unchanged-test-value" });
        await context.SaveChangesAsync();
        // IDs need not start at one: translations must use the generated language IDs.
        await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"SupportedLanguages\" ALTER COLUMN \"Id\" RESTART WITH 100");

        Check(await new ResumeSeeder(context).SeedAsync(), "Empty portfolio should be seeded even when an admin exists.");
        context.ChangeTracker.Clear();
        var languages = await context.SupportedLanguages.ToListAsync();
        Check(languages.Count == 3 && languages.All(language => language.Id >= 100), "Language IDs were not generated correctly.");
        Check(languages.Single(language => language.IsDefault).Code == "en", "Expected exactly one enabled default.");
        Check(languages.Single(language => language.Code == "fa").IsRtl, "Persian must use RTL.");

        var profile = await context.Profiles.Include(item => item.Translations).SingleAsync();
        Check(profile.Translations.Count == 3, "Profile needs all three translations.");
        Check(profile.Translations.All(translation => languages.Any(language => language.Id == translation.SupportedLanguageId)), "A translation references the wrong language.");
        Check(profile.Translations.All(translation => translation.ResumeUrl is null), "The private source PDF must not become a public download.");
        var project = await context.Projects.Include(item => item.TechnologySkills).SingleAsync();
        Check(project.TechnologySkills.Count == 5 && project.TechnologySkills.All(skill => skill.ParentId is not null), "Project skills must reuse the skill tree.");
        Check(await context.WorkExperiences.CountAsync() == 4, "Non-engineering employment must not inflate engineering experience.");
        Check(await context.Educations.AnyAsync(degree => degree.StartDate == 2023 && degree.EndDate == 2026), "The clarified degree dates must be preserved.");
        Check(await context.Users.CountAsync() == 1, "Admin accounts must remain untouched.");
        Check((await context.Users.SingleAsync()).HashedPassword == "unchanged-test-value", "Admin credentials changed.");
        Check(await context.SkillTranslations.CountAsync() == 3 * await context.Skills.CountAsync(), "Every skill needs three translations.");
        Check(await context.CustomSectionItemTranslations.CountAsync() == 3 * await context.CustomSectionItems.CountAsync(), "Community items need three translations.");
    }

    public static async Task PreservesLaterEdits(TestDatabase database)
    {
        await using (var context = database.Open())
        {
            await new ResumeSeeder(context).SeedAsync();
            var profile = await context.Profiles.SingleAsync();
            profile.FirstName = "Edited by owner";
            await context.SaveChangesAsync();
        }
        await using var restarted = database.Open();
        Check(!await new ResumeSeeder(restarted).SeedAsync(), "A second startup should skip the seed.");
        Check(await restarted.Profiles.CountAsync() == 1 && await restarted.Projects.CountAsync() == 1, "Repeated startup duplicated content.");
        Check((await restarted.Profiles.SingleAsync()).FirstName == "Edited by owner", "Seed overwrote an owner's edit.");
    }

    public static async Task PreservesPartialPortfolio(TestDatabase database)
    {
        await using var context = database.Open();
        context.SupportedLanguages.Add(new SupportedLanguage { Code = "de", Name = "Existing language", IsDefault = true });
        await context.SaveChangesAsync();
        Check(!await new ResumeSeeder(context).SeedAsync(), "Partially populated portfolios should not be mixed with résumé data.");
        Check(!await context.Profiles.AnyAsync(), "Seed unexpectedly added a profile.");
        Check((await context.SupportedLanguages.SingleAsync()).Name == "Existing language", "Seed changed existing content.");
    }

    public static async Task RollsBackOnFailure(TestDatabase database)
    {
        var failed = false;
        await using (var context = database.Open(new FailAfterSaving()))
        {
            try
            {
                await new ResumeSeeder(context).SeedAsync();
            }
            catch (InjectedFailure)
            {
                failed = true;
            }
        }
        Check(failed, "Failure injection did not execute.");
        await using var restarted = database.Open();
        Check(!await restarted.SupportedLanguages.AnyAsync() && !await restarted.Profiles.AnyAsync()
              && !await restarted.Contacts.AnyAsync() && !await restarted.Skills.AnyAsync(), "A failed seed left partial data.");
        Check(await new ResumeSeeder(restarted).SeedAsync(), "Retry after rollback should create the full portfolio.");
    }

    public static async Task SerializesConcurrentStartups(TestDatabase database)
    {
        await using var first = database.Open();
        await using var second = database.Open();
        var results = await Task.WhenAll(new ResumeSeeder(first).SeedAsync(), new ResumeSeeder(second).SeedAsync());
        Check(results.Count(created => created) == 1, "Exactly one concurrent seed should create content.");
        await using var verify = database.Open();
        Check(await verify.Profiles.CountAsync() == 1 && await verify.SupportedLanguages.CountAsync() == 3, "Concurrent startup duplicated content.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private sealed class InjectedFailure : Exception;

    private sealed class FailAfterSaving : SaveChangesInterceptor
    {
        public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
            => throw new InjectedFailure();
    }
}
