using Microsoft.EntityFrameworkCore;

namespace SinaHM.Data.Seeding;

/// <summary>Initial portfolio content only. Existing content and admin accounts are never replaced.</summary>
public sealed class ResumeSeeder(SinaHMDbContext context)
{
    public async Task<bool> SeedAsync(CancellationToken cancellationToken = default)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        // Serialize simultaneous startup attempts. PostgreSQL releases this lock with the transaction.
        await context.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(584002347001)", cancellationToken);
        if (await HasPortfolioContentAsync(cancellationToken))
            return false;

        var languages = ResumeProfile.Languages();
        var skills = ResumeSkills.Create(languages);

        context.SupportedLanguages.AddRange(languages);
        context.Profiles.Add(ResumeProfile.Create(languages));
        context.Contacts.AddRange(ResumeProfile.Contacts());
        context.Languages.AddRange(ResumeProfile.SpokenLanguages());
        context.Skills.AddRange(skills.Values);
        context.WorkExperiences.AddRange(ResumeExperience.Create(languages, skills));
        var berger = ResumeProjectsAndEducation.BergerPlatform(languages, skills);
        berger.DisplayOrder = 2;
        context.Projects.AddRange(
            ResumeCurrentWork.DeutschRoom(languages, skills),
            ResumeCurrentWork.Portfolio(languages, skills),
            berger);
        context.Researches.Add(ResumeCurrentWork.ContinualEtc(languages));
        context.Educations.AddRange(
            ResumeProjectsAndEducation.ComputerScienceDegree(languages),
            ResumeProjectsAndEducation.AerospaceDegree(languages));
        context.Certifications.Add(ResumeProjectsAndEducation.GermanCertificate(languages));
        context.CustomSections.AddRange(
            ResumeCommunity.Volunteering(languages),
            ResumeCommunity.AdditionalExperience(languages));

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    private async Task<bool> HasPortfolioContentAsync(CancellationToken cancellationToken)
        => await context.SupportedLanguages.AnyAsync(cancellationToken)
           || await context.Profiles.AnyAsync(cancellationToken)
           || await context.Skills.AnyAsync(cancellationToken)
           || await context.Projects.AnyAsync(cancellationToken)
           || await context.WorkExperiences.AnyAsync(cancellationToken)
           || await context.Educations.AnyAsync(cancellationToken)
           || await context.Certifications.AnyAsync(cancellationToken)
           || await context.Researches.AnyAsync(cancellationToken)
           || await context.FavoriteBooks.AnyAsync(cancellationToken)
           || await context.Languages.AnyAsync(cancellationToken)
           || await context.Contacts.AnyAsync(cancellationToken)
           || await context.CustomSections.AnyAsync(cancellationToken);
}
