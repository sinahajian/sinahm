using SinaHM.Contracts.Certifications;
using SinaHM.Contracts.Contacts;
using SinaHM.Contracts.CustomSections;
using SinaHM.Contracts.Educations;
using SinaHM.Contracts.FavoriteBooks;
using SinaHM.Contracts.Languages;
using SinaHM.Contracts.Profiles;
using SinaHM.Contracts.Projects;
using SinaHM.Contracts.Researches;
using SinaHM.Contracts.Skills;
using SinaHM.Contracts.SupportedLanguages;
using SinaHM.Contracts.WorkExperiences;
using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Application.Mappings;

/// <summary>
/// Entity → admin DTO: the stored values in the shape of the save request, so a DTO sent back to PUT
/// unchanged changes nothing. Unlike the public mappings nothing is filled in or left out: no language
/// fallback, empty optional fields stay null, and every translation and skill is included, also
/// those of disabled languages and hidden skills (an update deletes what its request leaves out).
/// </summary>
internal static class AdminMappings
{
    public static ProfileAdminDto ToAdminDto(this Profile profile) => new()
    {
        Id = profile.Id,
        DisplayOrder = profile.DisplayOrder,
        IsVisible = profile.IsVisible,
        FirstName = profile.FirstName,
        LastName = profile.LastName,
        DisplayName = profile.DisplayName,
        IsAvailable = profile.IsAvailable,
        PhotoUrl = profile.PhotoUrl,
        Translations = MapTranslations(profile.Translations, t => new ProfileTranslationRequest
        {
            LangCode = t.SupportedLanguage.Code,
            Title = t.Title,
            Description = t.Description,
            AboutMe = t.AboutMe,
            Location = t.Location,
            Hobbies = t.Hobbies,
            ResumeUrl = t.ResumeUrl,
        }),
    };

    public static SkillAdminDto ToAdminDto(this Skill skill) => new()
    {
        Id = skill.Id,
        DisplayOrder = skill.DisplayOrder,
        IsVisible = skill.IsVisible,
        ParentId = skill.ParentId,
        Level = skill.Level?.ToString(),
        IconUrl = skill.IconUrl,
        Translations = MapTranslations(skill.Translations, t => new SkillTranslationRequest
        {
            LangCode = t.SupportedLanguage.Code,
            Name = t.Name,
            Description = t.Description,
        }),
    };

    public static ProjectAdminDto ToAdminDto(this Project project) => new()
    {
        Id = project.Id,
        DisplayOrder = project.DisplayOrder,
        IsVisible = project.IsVisible,
        TechnologySkillIds = SkillIds(project.TechnologySkills),
        ArchitectureSkillIds = SkillIds(project.ArchitectureSkills),
        AndroidUrl = project.AndroidUrl,
        IosUrl = project.IosUrl,
        GitHubUrl = project.GitHubUrl,
        DemoUrl = project.DemoUrl,
        WebsiteUrl = project.WebsiteUrl,
        CoverImageUrl = project.CoverImageUrl,
        Images = project.Images,
        StartDate = project.StartDate,
        EndDate = project.EndDate,
        Status = project.Status.ToString(),
        Type = project.Type.ToString(),
        IsFeatured = project.IsFeatured,
        Translations = MapTranslations(project.Translations, t => new ProjectTranslationRequest
        {
            LangCode = t.SupportedLanguage.Code,
            Name = t.Name,
            ShortDescription = t.ShortDescription,
            Description = t.Description,
            Overview = t.Overview,
            MyResponsibilities = t.MyResponsibilities,
        }),
    };

    public static EducationAdminDto ToAdminDto(this Education education) => new()
    {
        Id = education.Id,
        DisplayOrder = education.DisplayOrder,
        IsVisible = education.IsVisible,
        StartDate = education.StartDate,
        EndDate = education.EndDate,
        Grade = education.Grade,
        InstituteLogoUrl = education.InstituteLogoUrl,
        Translations = MapTranslations(education.Translations, t => new EducationTranslationRequest
        {
            LangCode = t.SupportedLanguage.Code,
            InstituteName = t.InstituteName,
            DegreeName = t.DegreeName,
            FieldOfStudy = t.FieldOfStudy,
            Description = t.Description,
        }),
    };

    public static CertificationAdminDto ToAdminDto(this Certification certification) => new()
    {
        Id = certification.Id,
        DisplayOrder = certification.DisplayOrder,
        IsVisible = certification.IsVisible,
        Institute = certification.Institute,
        Level = certification.Level,
        IssueDate = certification.IssueDate,
        ExpirationDate = certification.ExpirationDate,
        CredentialId = certification.CredentialId,
        CredentialUrl = certification.CredentialUrl,
        ImageUrl = certification.ImageUrl,
        Translations = MapTranslations(certification.Translations, t => new CertificationTranslationRequest
        {
            LangCode = t.SupportedLanguage.Code,
            Name = t.Name,
            Description = t.Description,
        }),
    };

    public static LanguageAdminDto ToAdminDto(this Language language) => new()
    {
        Id = language.Id,
        DisplayOrder = language.DisplayOrder,
        IsVisible = language.IsVisible,
        Name = language.Name,
        Level = language.Level.ToString(),
        Certificate = language.Certificate,
    };

    public static FavoriteBookAdminDto ToAdminDto(this FavoriteBook book) => new()
    {
        Id = book.Id,
        DisplayOrder = book.DisplayOrder,
        IsVisible = book.IsVisible,
        CoverImageUrl = book.CoverImageUrl,
        Author = book.Author,
        Translations = MapTranslations(book.Translations, t => new FavoriteBookTranslationRequest
        {
            LangCode = t.SupportedLanguage.Code,
            Title = t.Title,
            Notes = t.Notes,
        }),
    };

    public static ResearchAdminDto ToAdminDto(this Research research) => new()
    {
        Id = research.Id,
        DisplayOrder = research.DisplayOrder,
        IsVisible = research.IsVisible,
        Authors = research.Authors,
        Publisher = research.Publisher,
        ConferenceName = research.ConferenceName,
        Doi = research.DOI,
        PublicationUrl = research.PublicationUrl,
        GitHubUrl = research.GitHubUrl,
        PublicationDate = research.PublicationDate,
        Status = research.Status.ToString(),
        Translations = MapTranslations(research.Translations, t => new ResearchTranslationRequest
        {
            LangCode = t.SupportedLanguage.Code,
            Title = t.Title,
            Abstract = t.Abstract,
            Keywords = t.Keywords,
        }),
    };

    public static WorkExperienceAdminDto ToAdminDto(this WorkExperience work) => new()
    {
        Id = work.Id,
        DisplayOrder = work.DisplayOrder,
        IsVisible = work.IsVisible,
        CompanyName = work.CompanyName,
        StartDate = work.StartDate,
        EndDate = work.EndDate,
        CompanyLogoUrl = work.CompanyLogoUrl,
        CompanyWebsite = work.CompanyWebsite,
        SkillIds = SkillIds(work.Skills),
        Translations = MapTranslations(work.Translations, t => new WorkExperienceTranslationRequest
        {
            LangCode = t.SupportedLanguage.Code,
            JobTitle = t.JobTitle,
            Location = t.Location,
            Description = t.Description,
            Responsibilities = t.Responsibilities,
            Achievements = t.Achievements,
        }),
    };

    public static ContactAdminDto ToAdminDto(this Contact contact) => new()
    {
        Id = contact.Id,
        DisplayOrder = contact.DisplayOrder,
        IsVisible = contact.IsVisible,
        Type = contact.Type.ToString(),
        Value = contact.Value,
        Url = contact.Url,
    };

    public static CustomSectionAdminDto ToAdminDto(this CustomSection section) => new()
    {
        Id = section.Id,
        DisplayOrder = section.DisplayOrder,
        IsVisible = section.IsVisible,
        Slug = section.Slug,
        IconUrl = section.IconUrl,
        CoverImageUrl = section.CoverImageUrl,
        Images = section.Images,
        ExternalUrl = section.ExternalUrl,
        ShowInDock = section.ShowInDock,
        Translations = MapTranslations(section.Translations, t => new CustomSectionTranslationRequest
        {
            LangCode = t.SupportedLanguage.Code,
            Name = t.Name,
            ShortDescription = t.ShortDescription,
            Description = t.Description,
        }),
    };

    public static CustomSectionItemAdminDto ToAdminDto(this CustomSectionItem item) => new()
    {
        Id = item.Id,
        DisplayOrder = item.DisplayOrder,
        IsVisible = item.IsVisible,
        CustomSectionId = item.CustomSectionId,
        ImageUrl = item.ImageUrl,
        Link = item.Link,
        Translations = MapTranslations(item.Translations, t => new CustomSectionItemTranslationRequest
        {
            LangCode = t.SupportedLanguage.Code,
            Title = t.Title,
            Description = t.Description,
        }),
    };

    public static SupportedLanguageAdminDto ToAdminDto(this SupportedLanguage language) => new()
    {
        Id = language.Id,
        DisplayOrder = language.DisplayOrder,
        IsVisible = language.IsVisible,
        Code = language.Code,
        Name = language.Name,
        NativeName = language.NativeName,
        IsDefault = language.IsDefault,
        IsEnabled = language.IsEnabled,
        IsRtl = language.IsRtl,
    };

    /// <summary>Every translation, in the order of the site's languages. Needs Translation.SupportedLanguage to be loaded.</summary>
    private static List<TRequest> MapTranslations<TTranslation, TRequest>(IEnumerable<TTranslation> translations, Func<TTranslation, TRequest> map)
        where TTranslation : TranslationEntity
        => translations
            .OrderBy(t => t.SupportedLanguage.DisplayOrder)
            .ThenBy(t => t.SupportedLanguage.Code, StringComparer.Ordinal)
            .Select(map)
            .ToList();

    private static List<int> SkillIds(IEnumerable<Skill> skills)
        => skills
            .OrderBy(s => s.DisplayOrder)
            .ThenBy(s => s.Id)
            .Select(s => s.Id)
            .ToList();
}
