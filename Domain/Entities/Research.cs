using SinaHM.Domain.Common;
using SinaHM.Domain.Enums;
using SinaHM.Domain.Translations;

namespace SinaHM.Domain.Entities;

public class Research : SortableEntity, ITranslatable<ResearchTranslation>
{
    public List<string> Authors { get; set; } = new();

    public string? Publisher { get; set; }

    public string? ConferenceName { get; set; }

    public string? DOI { get; set; }

    public string? PublicationUrl { get; set; }

    public string? GitHubUrl { get; set; }

    public DateOnly? PublicationDate { get; set; }

    public ResearchStatus Status { get; set; }

    public List<ResearchTranslation> Translations { get; set; } = new();
}
