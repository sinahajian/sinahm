using sinahm.Application.Common.Validation;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.WorkExperiences;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.WorkExperiences.Commands;

internal sealed class WorkExperienceWriter(TranslationService translations, ISkillRepository skills)
    : IEntityWriter<WorkExperience, SaveWorkExperienceRequest>
{
    public async Task ApplyAsync(WorkExperience entity, SaveWorkExperienceRequest request, CancellationToken cancellationToken)
    {
        var v = new ValidationBuilder();
        v.Required(request.CompanyName, nameof(request.CompanyName));
        if (request.StartDate == default)
            v.Add(nameof(request.StartDate), "This field is required.");
        v.DateRange<DateOnly>(request.StartDate, request.EndDate, nameof(request.EndDate));
        var workSkills = await SkillReferences.LoadAsync(skills, request.SkillIds, nameof(request.SkillIds), v, cancellationToken);
        var languageIds = await translations.ResolveAsync(request.Translations, v, cancellationToken);
        v.ForEach(request.Translations, "Translations", (t, field) => v.Required(t.JobTitle, $"{field}.JobTitle"));
        v.ThrowIfInvalid();

        entity.CompanyName = request.CompanyName.Clean();
        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;
        entity.CompanyLogoUrl = request.CompanyLogoUrl.NullIfEmpty();
        entity.CompanyWebsite = request.CompanyWebsite.NullIfEmpty();
        entity.ApplyOrdering(request);

        entity.Skills.Clear();
        entity.Skills.AddRange(workSkills);

        TranslationService.Sync(entity.Translations, request.Translations, languageIds, (t, r) =>
        {
            t.JobTitle = r.JobTitle.Clean();
            t.Location = r.Location.Clean();
            t.Description = r.Description.Clean();
            t.Responsibilities = r.Responsibilities.CleanList();
            t.Achievements = r.Achievements.CleanList();
        });
    }
}
