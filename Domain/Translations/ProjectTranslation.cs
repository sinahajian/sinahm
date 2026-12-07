using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Translations;

public class ProjectTranslation : TranslationEntity
{
    public int ProjectId { get; set; }

    public Project Project { get; set; } = null!;

    public string Name { get; set; } = string.Empty;

    public string ShortDescription { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Overview { get; set; } = string.Empty;

    public string? MyResponsibilities { get; set; }
}
