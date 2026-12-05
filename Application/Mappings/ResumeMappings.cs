using sinahm.Contracts.Certifications;
using sinahm.Contracts.Educations;
using sinahm.Contracts.Researches;
using sinahm.Contracts.WorkExperiences;
using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Mappings;

/// <summary>Education, certification, research and work experience.</summary>
internal static class ResumeMappings
{
    public static EducationDto ToEducationDto(this Education education, string langCode)
    {
        var t = education.GetTranslation(langCode);
        return new EducationDto
        {
            Id = education.Id,
            InstituteName = t?.InstituteName ?? string.Empty,
            DegreeName = t?.DegreeName ?? string.Empty,
            FieldOfStudy = t?.FieldOfStudy ?? string.Empty,
            Description = t?.Description,
            StartDate = education.StartDate,
            EndDate = education.EndDate,
            Grade = education.Grade,
            InstituteLogoUrl = education.InstituteLogoUrl,
        };
    }

    public static CertificationDto ToCertificationDto(this Certification certification, string langCode, DateOnly today)
    {
        var t = certification.GetTranslation(langCode);
        return new CertificationDto
        {
            Id = certification.Id,
            Name = t?.Name ?? string.Empty,
            Description = t?.Description,
            Institute = certification.Institute,
            Level = certification.Level,
            IssueDate = certification.IssueDate,
            ExpirationDate = certification.ExpirationDate,
            IsExpired = certification.ExpirationDate is { } expires && expires < today,
            CredentialId = certification.CredentialId,
            CredentialUrl = certification.CredentialUrl,
            ImageUrl = certification.ImageUrl,
        };
    }

    public static ResearchDto ToResearchDto(this Research research, string langCode)
    {
        var t = research.GetTranslation(langCode);
        return new ResearchDto
        {
            Id = research.Id,
            Title = t?.Title ?? string.Empty,
            Abstract = t?.Abstract ?? string.Empty,
            Keywords = t?.Keywords ?? [],
            Authors = research.Authors,
            Publisher = research.Publisher,
            ConferenceName = research.ConferenceName,
            Doi = research.DOI,
            PublicationUrl = research.PublicationUrl,
            GitHubUrl = research.GitHubUrl,
            PublicationDate = research.PublicationDate,
            Status = research.Status.ToString(),
        };
    }

    public static WorkExperienceDto ToWorkExperienceDto(this WorkExperience work, string langCode)
    {
        var t = work.GetTranslation(langCode);
        return new WorkExperienceDto
        {
            Id = work.Id,
            CompanyName = work.CompanyName,
            JobTitle = t?.JobTitle ?? string.Empty,
            Location = t?.Location ?? string.Empty,
            Description = t?.Description ?? string.Empty,
            Responsibilities = t?.Responsibilities ?? [],
            Achievements = t?.Achievements ?? [],
            StartDate = work.StartDate,
            EndDate = work.EndDate,
            IsCurrent = work.IsCurrent,
            CompanyLogoUrl = work.CompanyLogoUrl,
            CompanyWebsite = work.CompanyWebsite,
            Skills = work.Skills.ToSkillSummaryDtos(langCode),
        };
    }
}
