using SinaHM.Contracts.Profiles;
using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Application.Mappings;

internal static class ProfileMappings
{
    public static ShortProfileDto ToShortProfileDto(this Profile profile, string langCode)
    {
        var t = profile.GetTranslation(langCode);
        return new ShortProfileDto
        {
            FullName = FullName(profile),
            DisplayName = profile.DisplayName ?? FullName(profile),
            Title = t?.Title ?? string.Empty,
            Location = t?.Location ?? string.Empty,
            PhotoUrl = profile.PhotoUrl,
            IsAvailable = profile.IsAvailable,
        };
    }

    public static ProfileDto ToProfileDto(this Profile profile, string langCode)
    {
        var t = profile.GetTranslation(langCode);
        return new ProfileDto
        {
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            FullName = FullName(profile),
            DisplayName = profile.DisplayName ?? FullName(profile),
            Title = t?.Title ?? string.Empty,
            Description = t?.Description ?? string.Empty,
            AboutMe = t?.AboutMe ?? string.Empty,
            Location = t?.Location ?? string.Empty,
            Hobbies = t?.Hobbies ?? [],
            PhotoUrl = profile.PhotoUrl,
            ResumeUrl = t?.ResumeUrl,
            IsAvailable = profile.IsAvailable,
        };
    }

    public static AboutMeDto ToAboutMeDto(this Profile profile, string langCode)
    {
        var t = profile.GetTranslation(langCode);
        return new AboutMeDto
        {
            AboutMe = t?.AboutMe ?? string.Empty,
            Location = t?.Location ?? string.Empty,
            Hobbies = t?.Hobbies ?? [],
            PhotoUrl = profile.PhotoUrl,
            ResumeUrl = t?.ResumeUrl,
        };
    }

    private static string FullName(Profile profile) => $"{profile.FirstName} {profile.LastName}".Trim();
}
