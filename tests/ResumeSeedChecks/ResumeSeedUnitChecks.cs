using Microsoft.EntityFrameworkCore;
using SinaHM.Data;
using SinaHM.Data.Seeding;
using SinaHM.Domain.Enums;

namespace SinaHM.ResumeSeedChecks;

// Database-free checks; the PostgreSQL scenarios remain an explicit, separate command.
internal static class ResumeSeedUnitChecks
{
    public static void Run()
    {
        var languages = ResumeProfile.Languages();
        var profile = ResumeProfile.Create(languages);
        var contacts = ResumeProfile.Contacts();
        var spoken = ResumeProfile.SpokenLanguages();
        var skills = ResumeSkills.Create(languages);
        var projects = ResumeProjects.All(languages, skills);
        var research = ResumeResearch.ContinualEtc(languages);
        var shiraz = ResumeEducation.ComputerEngineeringDegree(languages);

        Check(profile.FirstName == "Sina" && profile.LastName == "Hajianmanesh"
            && profile.DisplayName == "Sina Manesh" && profile.IsAvailable, "Approved public identity and availability");
        Check(profile.Translations.All(item => item.ResumeUrl is null), "Private source CV is never linked");
        Check(spoken.Single(item => item.Name == "English").Level == LanguageLevel.B2
            && Enum.GetNames<LanguageLevel>().SequenceEqual(["A1", "A2", "B1", "B2", "C1", "C2", "Native"]), "English B2 and unchanged CEFR model");
        Check(contacts.Single(item => item.Type == ContactType.Email).Url == "mailto:sina@sinahm.de"
            && contacts.Single(item => item.Type == ContactType.Website).Url == "https://sinahm.de"
            && contacts.Single(item => item.Type == ContactType.ORCID).Url == "https://orcid.org/0009-0004-5753-4035"
            && (int)ContactType.Other == 6 && (int)ContactType.ORCID == 7, "Public contacts and stored enum compatibility");
        Check(projects.All(project => project.Translations.Count == languages.Count
                && project.TechnologySkills.All(skill => skills.Values.Contains(skill)))
            && research.Translations.Count == languages.Count
            && !projects.Any(project => project.GitHubUrl == research.GitHubUrl), "Translated inventory and shared skill references");

        string English(Domain.Entities.Project project) => project.Translations.Single(t => t.SupportedLanguage.Code == "en").Name;
        var expectedNames = new[] { "Sprachschule Berger", "TourAntalya", "DeutschRoom", "PaperToWorld",
            "Sohrevardi School", "Website for a tool retailer", "Lernbox", "AtomicPlanner" };
        var names = projects.Select(English).ToArray();
        var expectedFeatured = new[] { "Sprachschule Berger", "TourAntalya", "DeutschRoom", "PaperToWorld" };
        Check(expectedNames.All(names.Contains)
            && names.Where(expectedNames.Contains).SequenceEqual(expectedNames)
            && names.Distinct().Count() == names.Length
            && expectedFeatured.All(name => projects.Any(project => English(project) == name && project.IsFeatured)),
            "Approved project list, order and featured projects (additional projects allowed)");
        Check(projects.All(project => project.TechnologySkills.Count > 0 && project.CoverImageUrl is not null
                && project.CoverImageUrl.StartsWith("/media/projects/", StringComparison.Ordinal))
            && projects.Where(project => project.GitHubUrl is not null).Select(project => project.GitHubUrl).SequenceEqual(["https://github.com/sinahajian/DeutschRoom"])
            && projects.SelectMany(project => project.Translations).All(t => !t.Name.Contains("Aryana", StringComparison.OrdinalIgnoreCase)
                && !t.Description.Contains("Aryana", StringComparison.OrdinalIgnoreCase)), "Covers, only public repositories, unnamed tool retailer");
        Check(shiraz.EndDate == 2027 && shiraz.Translations.All(t => t.FieldOfStudy is "Computer Engineering" or "Technische Informatik" or "مهندسی کامپیوتر")
            && profile.Translations.Single(t => t.SupportedLanguage.Code == "en").Title == "Software Engineer / .NET Developer", "Approved degree and title");

        var community = new[] { ResumeCommunity.Volunteering(languages), ResumeCommunity.AdditionalExperience(languages) };
        var publicCopy = skills.Values.SelectMany(skill => skill.Translations.Select(t => t.Description))
            .Concat(community.SelectMany(section => section.Translations.Select(t => t.Description)))
            .Concat(community.SelectMany(section => section.Items.SelectMany(item => item.Translations.Select(t => t.Description))));
        var internalPhrases = new[] { "supplied resume", "stated in the resume", "described in the resume", "laut Lebenslauf", "bereitgestelltem Lebenslauf", "مطابق رزومه", "ذکرشده در رزومه", "Excellent" };
        Check(publicCopy.All(copy => !internalPhrases.Any(phrase => (copy ?? "").Contains(phrase, StringComparison.OrdinalIgnoreCase))), "Public copy excludes internal source wording");

        // These metadata operations construct the model but never open a database connection.
        using var context = new SinaHMDbContext(new DbContextOptionsBuilder<SinaHMDbContext>()
            .UseNpgsql("Host=127.0.0.1;Database=metadata_only;Username=unused;Password=unused").Options);
        Check(!context.Database.HasPendingModelChanges()
            && context.Database.GetMigrations().Contains("20261209100935_UpdateResumeSeed")
            && context.Database.GetMigrations().Contains("20261209120224_AddProfileDisplayName"), "Runtime model matches preserved migration history");
        Console.WriteLine("All 10 database-free backend unit checks passed.");
    }

    private static void Check(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException(name);
        Console.WriteLine($"PASS {name}");
    }
}
