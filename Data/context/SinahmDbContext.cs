using Microsoft.EntityFrameworkCore;
using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.Entities;
using sinahm.Domain.Model.TranslationsModel;


namespace sinahm.Data;

public class SinahmDbContext : DbContext
{
    public SinahmDbContext(DbContextOptions<SinahmDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<SupportedLanguage> SupportedLanguages => Set<SupportedLanguage>();
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<Education> Educations => Set<Education>();
    public DbSet<WorkExperience> WorkExperiences => Set<WorkExperience>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Research> Researches => Set<Research>();
    public DbSet<Certification> Certifications => Set<Certification>();
    public DbSet<CustomSection> CustomSections => Set<CustomSection>();
    public DbSet<CustomSectionItem> CustomSectionItems => Set<CustomSectionItem>();

    public DbSet<ProfileTranslation> ProfileTranslations => Set<ProfileTranslation>();
    public DbSet<SkillTranslation> SkillTranslations => Set<SkillTranslation>();
    public DbSet<EducationTranslation> EducationTranslations => Set<EducationTranslation>();
    public DbSet<WorkExperienceTranslation> WorkExperienceTranslations => Set<WorkExperienceTranslation>();
    public DbSet<ProjectTranslation> ProjectTranslations => Set<ProjectTranslation>();
    public DbSet<ResearchTranslation> ResearchTranslations => Set<ResearchTranslation>();
    public DbSet<CertificationTranslation> CertificationTranslations => Set<CertificationTranslation>();
    public DbSet<CustomSectionTranslation> CustomSectionTranslations => Set<CustomSectionTranslation>();
    public DbSet<CustomSectionItemTranslation> CustomSectionItemTranslations => Set<CustomSectionItemTranslation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Skill is shared by many projects / jobs, so these are many-to-many.
        // Without this, EF would treat them as one-to-many (a skill owned by one project).
        modelBuilder.Entity<Project>()
            .HasMany(p => p.TechnologySkills)
            .WithMany()
            .UsingEntity(j => j.ToTable("ProjectTechnologySkills"));

        modelBuilder.Entity<Project>()
            .HasMany(p => p.ArchitectureSkills)
            .WithMany()
            .UsingEntity(j => j.ToTable("ProjectArchitectureSkills"));

        modelBuilder.Entity<WorkExperience>()
            .HasMany(w => w.Skills)
            .WithMany()
            .UsingEntity(j => j.ToTable("WorkExperienceSkills"));

        modelBuilder.Entity<Skill>()
            .HasOne(s => s.Parent)
            .WithMany(s => s.Children)
            .HasForeignKey(s => s.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CustomSectionItem>()
            .HasOne(i => i.Section)
            .WithMany(s => s.Items)
            .HasForeignKey(i => i.CustomSectionId);

        modelBuilder.Entity<SupportedLanguage>()
            .HasIndex(l => l.NormalizedCode)
            .IsUnique();

        modelBuilder.Entity<SupportedLanguage>()
        .HasIndex(l => l.IsDefault)
        .IsUnique()
        .HasFilter("\"IsDefault\" = TRUE");



        modelBuilder.Entity<CertificationTranslation>()
        .HasIndex(t => new { t.SupportedLanguageId, t.CertificationId })
        .IsUnique();

        modelBuilder.Entity<CustomSectionItemTranslation>()
        .HasIndex(t => new { t.SupportedLanguageId, t.CustomSectionItemId })
        .IsUnique();

        modelBuilder.Entity<CustomSectionTranslation>()
        .HasIndex(t => new { t.SupportedLanguageId, t.CustomSectionId })
        .IsUnique();

        modelBuilder.Entity<EducationTranslation>()
        .HasIndex(t => new { t.SupportedLanguageId, t.EducationId })
        .IsUnique();

        modelBuilder.Entity<ProfileTranslation>()
        .HasIndex(t => new { t.SupportedLanguageId, t.ProfileId })
        .IsUnique();

        modelBuilder.Entity<ProjectTranslation>()
        .HasIndex(t => new { t.SupportedLanguageId, t.ProjectId })
        .IsUnique();

        modelBuilder.Entity<ResearchTranslation>()
        .HasIndex(t => new { t.SupportedLanguageId, t.ResearchId })
        .IsUnique();

        modelBuilder.Entity<SkillTranslation>()
       .HasIndex(t => new { t.SupportedLanguageId, t.SkillId })
       .IsUnique();

        modelBuilder.Entity<WorkExperienceTranslation>()
        .HasIndex(t => new { t.SupportedLanguageId, t.WorkExperienceId })
        .IsUnique();

        modelBuilder.Entity<CustomSection>()
        .HasIndex(cs => cs.Slug)
        .IsUnique();

        modelBuilder.Entity<User>()
        .HasIndex(u => u.UserName)
        .IsUnique();

        // Deleting a language must not delete its translations.
        // Disable it with IsEnabled = false instead, or delete its translations first.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                     .Where(t => typeof(BaseTranslationEntity).IsAssignableFrom(t.ClrType)))
        {
            foreach (var fk in entityType.GetForeignKeys()
                         .Where(fk => fk.PrincipalEntityType.ClrType == typeof(SupportedLanguage)))
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
