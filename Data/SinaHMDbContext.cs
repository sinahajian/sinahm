using Microsoft.EntityFrameworkCore;
using SinaHM.Data.Configurations;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Translations;

namespace SinaHM.Data;

/// <summary>
/// The PostgreSQL database. Every table is a DbSet below.
/// How tables relate (keys, indexes, delete rules) is in the Configurations folder.
/// </summary>
public class SinaHMDbContext(DbContextOptions<SinaHMDbContext> options) : DbContext(options)
{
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

        // Every IEntityTypeConfiguration class in this project (Configurations folder).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SinaHMDbContext).Assembly);

        // One rule for all nine translation tables.
        TranslationRules.Apply(modelBuilder);
    }
}
