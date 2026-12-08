using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Translations;

public class FavoriteBookTranslation : TranslationEntity
{
    public int FavoriteBookId { get; set; }
    public FavoriteBook FavoriteBook { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}
