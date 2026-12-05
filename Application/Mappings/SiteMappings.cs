using sinahm.Contracts.Contacts;
using sinahm.Contracts.CustomSections;
using sinahm.Contracts.Languages;
using sinahm.Contracts.SupportedLanguages;
using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Mappings;

/// <summary>Contacts, spoken languages, custom sections and site languages.</summary>
internal static class SiteMappings
{
    public static ContactDto ToContactDto(this Contact contact) => new()
    {
        Id = contact.Id,
        Type = contact.Type.ToString(),
        Value = contact.Value,
        Url = contact.Url,
    };

    public static LanguageDto ToLanguageDto(this Language language) => new()
    {
        Id = language.Id,
        Name = language.Name,
        Level = language.Level.ToString(),
        Certificate = language.Certificate,
    };

    public static SupportedLanguageDto ToSupportedLanguageDto(this SupportedLanguage language) => new()
    {
        Code = language.NormalizedCode,
        Name = language.Name,
        NativeName = language.NativeName,
        IsDefault = language.IsDefault,
        IsRtl = language.IsRtl,
    };

    public static CustomSectionDto ToCustomSectionDto(this CustomSection section, string langCode)
    {
        var t = section.GetTranslation(langCode);
        return new CustomSectionDto
        {
            Id = section.Id,
            Slug = section.Slug,
            Name = t?.Name ?? string.Empty,
            ShortDescription = t?.ShortDescription ?? string.Empty,
            IconUrl = section.IconUrl,
            CoverImageUrl = section.CoverImageUrl,
            ExternalUrl = section.ExternalUrl,
            ShowInDock = section.ShowInDock,
        };
    }

    public static CustomSectionDetailsDto ToCustomSectionDetailsDto(this CustomSection section, string langCode)
    {
        var t = section.GetTranslation(langCode);
        return new CustomSectionDetailsDto
        {
            Id = section.Id,
            Slug = section.Slug,
            Name = t?.Name ?? string.Empty,
            ShortDescription = t?.ShortDescription ?? string.Empty,
            Description = t?.Description ?? string.Empty,
            IconUrl = section.IconUrl,
            CoverImageUrl = section.CoverImageUrl,
            Images = section.Images,
            ExternalUrl = section.ExternalUrl,
            Items = section.Items
                .OrderBy(i => i.DisplayOrder)
                .Select(i =>
                {
                    var it = i.GetTranslation(langCode);
                    return new CustomSectionItemDto
                    {
                        Id = i.Id,
                        Title = it?.Title ?? string.Empty,
                        Description = it?.Description ?? string.Empty,
                        ImageUrl = i.ImageUrl,
                        Link = i.Link,
                    };
                })
                .ToList(),
        };
    }
}
