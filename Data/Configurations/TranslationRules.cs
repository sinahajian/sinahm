using Microsoft.EntityFrameworkCore;
using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Data.Configurations;

/// <summary>
/// Rules shared by every translation table (ProjectTranslation, SkillTranslation, ...):
/// 1. At most one translation per item and language: unique index (ItemId, SupportedLanguageId).
/// 2. A language that still has translations cannot be deleted (Restrict). Disable it instead.
///    Deleting the item itself still deletes its translations (Cascade).
/// </summary>
internal static class TranslationRules
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var translationTypes = modelBuilder.Model.GetEntityTypes()
            .Where(t => typeof(TranslationEntity).IsAssignableFrom(t.ClrType))
            .ToList();

        foreach (var entityType in translationTypes)
        {
            var languageKey = entityType.GetForeignKeys()
                .Single(fk => fk.PrincipalEntityType.ClrType == typeof(SupportedLanguage));
            var itemKey = entityType.GetForeignKeys()
                .Single(fk => fk.PrincipalEntityType.ClrType != typeof(SupportedLanguage));

            languageKey.DeleteBehavior = DeleteBehavior.Restrict;

            modelBuilder.Entity(entityType.ClrType)
                .HasIndex(itemKey.Properties[0].Name, languageKey.Properties[0].Name)
                .IsUnique();
        }
    }
}
