using SinaHM.Domain.Common;
using SinaHM.Domain.Translations;

namespace SinaHM.Domain.Entities;

public class FavoriteBook : SortableEntity, ITranslatable<FavoriteBookTranslation>
{
    public string CoverImageUrl { get; set; } = string.Empty;
    public string? Author { get; set; }
    public List<FavoriteBookTranslation> Translations { get; set; } = new();
}
