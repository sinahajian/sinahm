using SinaHM.Contracts.Projects;
using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Application.Mappings;

internal static class ProjectMappings
{
    public static ProjectNameDto ToProjectNameDto(this Project project, string langCode)
    {
        var t = project.GetTranslation(langCode);
        return new ProjectNameDto
        {
            Id = project.Id,
            Name = t?.Name ?? string.Empty,
            ShortDescription = t?.ShortDescription ?? string.Empty,
            CoverImageUrl = project.CoverImageUrl,
            Type = project.Type.ToString(),
            Status = project.Status.ToString(),
            IsFeatured = project.IsFeatured,
            AndroidUrl = project.AndroidUrl,
            IosUrl = project.IosUrl,
            GitHubUrl = project.GitHubUrl,
            DemoUrl = project.DemoUrl,
            WebsiteUrl = project.WebsiteUrl,
            TechnologySkills = project.TechnologySkills.ToSkillSummaryDtos(langCode),
            ArchitectureSkills = project.ArchitectureSkills.ToSkillSummaryDtos(langCode),
        };
    }

    public static ProjectDetailsDto ToProjectDetailsDto(this Project project, string langCode)
    {
        var t = project.GetTranslation(langCode);
        return new ProjectDetailsDto
        {
            Id = project.Id,
            Name = t?.Name ?? string.Empty,
            ShortDescription = t?.ShortDescription ?? string.Empty,
            Description = t?.Description ?? string.Empty,
            Overview = t?.Overview ?? string.Empty,
            MyResponsibilities = t?.MyResponsibilities,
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
            TechnologySkills = project.TechnologySkills.ToSkillSummaryDtos(langCode),
            ArchitectureSkills = project.ArchitectureSkills.ToSkillSummaryDtos(langCode),
        };
    }
}
