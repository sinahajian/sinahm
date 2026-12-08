using SinaHM.Application.Common.Validation;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Projects;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Enums;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Projects.Commands;

internal sealed class ProjectWriter(TranslationService translations, ISkillRepository skills) : IEntityWriter<Project, SaveProjectRequest>
{
    public async Task ApplyAsync(Project entity, SaveProjectRequest request, CancellationToken cancellationToken)
    {
        var v = new ValidationBuilder();
        var status = v.RequiredEnum<ProjectStatus>(request.Status, nameof(request.Status));
        var type = v.RequiredEnum<ProjectType>(request.Type, nameof(request.Type));
        v.DateRange(request.StartDate, request.EndDate, nameof(request.EndDate));
        var technologySkills = await SkillReferences.LoadAsync(skills, request.TechnologySkillIds, nameof(request.TechnologySkillIds), v, cancellationToken);
        var architectureSkills = await SkillReferences.LoadAsync(skills, request.ArchitectureSkillIds, nameof(request.ArchitectureSkillIds), v, cancellationToken);
        var languageIds = await translations.ResolveAsync(request.Translations, v, cancellationToken);
        v.ForEach(request.Translations, "Translations", (t, field) => v.Required(t.Name, $"{field}.Name"));
        v.WebUrl(request.GitHubUrl, nameof(request.GitHubUrl));
        v.WebUrl(request.WebsiteUrl, nameof(request.WebsiteUrl));
        v.WebUrl(request.DemoUrl, nameof(request.DemoUrl));
        v.WebUrl(request.AndroidUrl, nameof(request.AndroidUrl));
        v.WebUrl(request.IosUrl, nameof(request.IosUrl));
        v.ThrowIfInvalid();

        entity.AndroidUrl = request.AndroidUrl.NullIfEmpty();
        entity.IosUrl = request.IosUrl.NullIfEmpty();
        entity.GitHubUrl = request.GitHubUrl.NullIfEmpty();
        entity.DemoUrl = request.DemoUrl.NullIfEmpty();
        entity.WebsiteUrl = request.WebsiteUrl.NullIfEmpty();
        entity.CoverImageUrl = request.CoverImageUrl.NullIfEmpty();
        entity.Images = request.Images.CleanList();
        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;
        entity.Status = status;
        entity.Type = type;
        entity.IsFeatured = request.IsFeatured;
        entity.ApplyOrdering(request);

        entity.TechnologySkills.Clear();
        entity.TechnologySkills.AddRange(technologySkills);
        entity.ArchitectureSkills.Clear();
        entity.ArchitectureSkills.AddRange(architectureSkills);

        TranslationService.Sync(entity.Translations, request.Translations, languageIds, (t, r) =>
        {
            t.Name = r.Name.Clean();
            t.ShortDescription = r.ShortDescription.Clean();
            t.Description = r.Description.Clean();
            t.Overview = r.Overview.Clean();
            t.MyResponsibilities = r.MyResponsibilities.NullIfEmpty();
        });
    }
}
