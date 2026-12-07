namespace SinaHM.Contracts.Common;

/// <summary>One translation inside a create/update request.</summary>
public interface ITranslationRequest
{
    /// <summary>Language code of a SupportedLanguage, e.g. "en".</summary>
    string LangCode { get; }
}

/// <summary>Fields every sortable / hideable entity has.</summary>
public abstract record SortableRequest
{
    public int DisplayOrder { get; init; }
    public bool IsVisible { get; init; } = true;
}
