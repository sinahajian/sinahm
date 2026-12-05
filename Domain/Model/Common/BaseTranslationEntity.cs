using sinahm.Domain.Model.Entities;

namespace sinahm.Domain.Model.Common;

public abstract class BaseTranslationEntity : BaseEntity
{
    public int SupportedLanguageId { get; set; }

    public SupportedLanguage SupportedLanguage { get; set; } = null!;
}
