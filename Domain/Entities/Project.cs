using SinaHM.Domain.Common;
using SinaHM.Domain.Enums;
using SinaHM.Domain.Translations;

namespace SinaHM.Domain.Entities;

public class Project : SortableEntity, ITranslatable<ProjectTranslation>
{
    public List<Skill> TechnologySkills { get; set; } = new();

    public List<Skill> ArchitectureSkills { get; set; } = new();

    public string? AndroidUrl { get; set; }
    public string? IosUrl { get; set; }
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
