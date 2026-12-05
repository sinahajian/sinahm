using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.Enums;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Domain.Model.Entities;

public class Project : OrderBaseEntity, ITranslatable<ProjectTranslation>
{
    public List<Skill> TechnologySkills { get; set; } = new();

    public List<Skill> ArchitectureSkills { get; set; } = new();

    public string? GitHubUrl { get; set; }

    public string? DemoUrl { get; set; }

    public string? WebsiteUrl { get; set; }

    public string? CoverImageUrl { get; set; }

    public List<string> Images { get; set; } = new();

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public ProjectStatus Status { get; set; }

    public ProjectType Type { get; set; }

    public bool IsFeatured { get; set; }

    public List<ProjectTranslation> Translations { get; set; } = new();
}
