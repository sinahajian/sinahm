using SinaHM.Domain.Entities;
using SinaHM.Domain.Translations;

namespace SinaHM.Data.Seeding;

/// <summary>
/// The public texts of one project in one language.
/// Subtitle → "Overview" section, Short → card and page header, Detailed → "Details" section,
/// Contribution → "My contribution" section (null when the owner has not confirmed it).
/// </summary>
internal sealed record ProjectCopy(string Name, string Subtitle, string Short, string Detailed, string? Contribution = null);

/// <summary>All portfolio projects in display order. Placeholder covers live in SinaHM.Web/public/media/projects.</summary>
internal static class ResumeProjects
{
    public static Project[] All(IReadOnlyList<SupportedLanguage> languages, IReadOnlyDictionary<string, Skill> skills) =>
    [
        ResumeClientProjects.SprachschuleBerger(languages, skills),
        ResumeClientProjects.TourAntalya(languages, skills),
        ResumePersonalProjects.DeutschRoom(languages, skills),
        ResumePersonalProjects.PaperToWorld(languages, skills),
        ResumeClientProjects.SohrevardiSchool(languages, skills),
        ResumeClientProjects.ToolRetailerWebsite(languages, skills),
        ResumePersonalProjects.Lernbox(languages, skills),
        ResumePersonalProjects.AtomicPlanner(languages, skills),
    ];

    public static string Cover(string slug) => $"/media/projects/{slug}/cover.png";

    public static List<ProjectTranslation> Translate(
        IReadOnlyList<SupportedLanguage> languages, ProjectCopy english, ProjectCopy german, ProjectCopy persian)
        => ResumeTranslations.Create(languages, code =>
        {
            var copy = code switch { "de" => german, "fa" => persian, _ => english };
            return new ProjectTranslation
            {
                Name = copy.Name,
                Overview = copy.Subtitle,
                ShortDescription = copy.Short,
                Description = copy.Detailed,
                MyResponsibilities = copy.Contribution,
            };
        });
}
