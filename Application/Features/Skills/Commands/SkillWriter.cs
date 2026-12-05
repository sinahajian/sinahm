using sinahm.Application.Common.Validation;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Skills;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;
using sinahm.Domain.Model.Enums;

namespace sinahm.Application.Features.Skills.Commands;

internal sealed class SkillWriter(TranslationService translations, ISkillRepository skills) : IEntityWriter<Skill, SaveSkillRequest>
{
    public async Task ApplyAsync(Skill entity, SaveSkillRequest request, CancellationToken cancellationToken)
    {
        var v = new ValidationBuilder();
        var level = v.OptionalEnum<SkillLevel>(request.Level, nameof(request.Level));
        await ValidateParentAsync(entity, request.ParentId, v, cancellationToken);
        var languageIds = await translations.ResolveAsync(request.Translations, v, cancellationToken);
        v.ForEach(request.Translations, "Translations", (t, field) => v.Required(t.Name, $"{field}.Name"));
        v.ThrowIfInvalid();

        entity.ParentId = request.ParentId;
        entity.Level = level;
        entity.IconUrl = request.IconUrl.NullIfEmpty();
        entity.ApplyOrdering(request);

        TranslationService.Sync(entity.Translations, request.Translations, languageIds, (t, r) =>
        {
            t.Name = r.Name.Clean();
            t.Description = r.Description.Clean();
        });
    }

    /// <summary>The parent must exist and must not be this skill or one of its descendants.</summary>
    private async Task ValidateParentAsync(Skill entity, int? parentId, ValidationBuilder v, CancellationToken cancellationToken)
    {
        if (parentId is null) return;

        if (parentId == entity.Id)
        {
            v.Add("ParentId", "A skill cannot be its own parent.");
            return;
        }

        var current = await skills.GetByIdAsync(parentId.Value, cancellationToken);
        if (current is null)
        {
            v.Add("ParentId", $"Skill {parentId} does not exist.");
            return;
        }

        // Walk up from the new parent; reaching this skill would create a loop.
        while (entity.Id != 0 && current?.ParentId is int nextId)
        {
            if (nextId == entity.Id)
            {
                v.Add("ParentId", "This parent is a child of this skill; that would create a loop.");
                return;
            }

            current = await skills.GetByIdAsync(nextId, cancellationToken);
        }
    }
}
