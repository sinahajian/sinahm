using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinaHM.Domain.Entities;

namespace SinaHM.Data.Configurations;

/// <summary>Slugs are unique (they are part of the URL). Deleting a section deletes its items.</summary>
internal sealed class CustomSectionConfiguration : IEntityTypeConfiguration<CustomSection>
{
    public void Configure(EntityTypeBuilder<CustomSection> builder)
    {
        builder.HasIndex(s => s.Slug).IsUnique();

        builder.HasMany(s => s.Items)
            .WithOne(i => i.Section)
            .HasForeignKey(i => i.CustomSectionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
