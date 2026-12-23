using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinaHM.Domain.Entities;

namespace SinaHM.Data.Configurations;

public class AppConfiguration : IEntityTypeConfiguration<App>
{
    public void Configure(EntityTypeBuilder<App> builder)
    {
        builder.ToTable("Apps", table =>
        {
            table.HasCheckConstraint("CK_Apps_Platform", "\"Platform\" IN ('Android', 'iOS')");
            table.HasCheckConstraint("CK_Apps_Versions", "\"MinimumSupportedVersionCode\" > 0 AND \"LatestVersionCode\" >= \"MinimumSupportedVersionCode\"");
        });
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Platform).HasConversion<string>().HasMaxLength(10).IsRequired();
        builder.Property(x => x.AppIdentifier).HasMaxLength(255).IsRequired();
        builder.Property(x => x.UpdateMessage).HasMaxLength(2000).IsRequired();
        builder.Property(x => x.StoreUrl).HasMaxLength(2048).IsRequired();
        builder.HasIndex(x => new { x.AppIdentifier, x.Platform }).IsUnique();
    }
}
