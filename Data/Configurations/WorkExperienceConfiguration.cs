using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinaHM.Domain.Entities;

namespace SinaHM.Data.Configurations;

/// <summary>A skill is shared by many jobs: many-to-many join table (WorkExperienceId, SkillId).</summary>
internal sealed class WorkExperienceConfiguration : IEntityTypeConfiguration<WorkExperience>
{
    public void Configure(EntityTypeBuilder<WorkExperience> builder)
    {
        builder.HasMany(w => w.Skills)
            .WithMany()
            .UsingEntity(
                "WorkExperienceSkills",
                skill => skill.HasOne(typeof(Skill)).WithMany().HasForeignKey("SkillId"),
                work => work.HasOne(typeof(WorkExperience)).WithMany().HasForeignKey("WorkExperienceId"));
    }
}
