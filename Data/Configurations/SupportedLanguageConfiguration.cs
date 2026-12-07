using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinaHM.Domain.Entities;

namespace SinaHM.Data.Configurations;

/// <summary>Language codes are unique, and the database allows only one default language.</summary>
internal sealed class SupportedLanguageConfiguration : IEntityTypeConfiguration<SupportedLanguage>
{
    public void Configure(EntityTypeBuilder<SupportedLanguage> builder)
    {
        builder.HasIndex(l => l.Code).IsUnique();

        // Unique only among rows where IsDefault is true → at most one default.
        builder.HasIndex(l => l.IsDefault)
            .IsUnique()
            .HasFilter("\"IsDefault\" = TRUE");
    }
}
