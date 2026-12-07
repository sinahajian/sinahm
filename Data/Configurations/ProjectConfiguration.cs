using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinaHM.Domain.Entities;

namespace SinaHM.Data.Configurations;

/// <summary>
/// A skill is shared by many projects, so both skill lists are many-to-many,
/// each in its own join table with clear column names (ProjectId, SkillId).
/// </summary>
internal sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.HasMany(p => p.TechnologySkills)
            .WithMany()
            .UsingEntity(
                "ProjectTechnologySkills",
                skill => skill.HasOne(typeof(Skill)).WithMany().HasForeignKey("SkillId"),
                project => project.HasOne(typeof(Project)).WithMany().HasForeignKey("ProjectId"));

        builder.HasMany(p => p.ArchitectureSkills)
            .WithMany()
            .UsingEntity(
                "ProjectArchitectureSkills",
                skill => skill.HasOne(typeof(Skill)).WithMany().HasForeignKey("SkillId"),
                project => project.HasOne(typeof(Project)).WithMany().HasForeignKey("ProjectId"));
    }
}
