using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SinaHM.Data.Repositories;
using SinaHM.Data.Seeding;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Data;

public static class DependencyInjection
{
    /// <summary>Registers the PostgreSQL DbContext, all repositories and the unit of work (all scoped = one per request).</summary>
    public static IServiceCollection AddData(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<SinaHMDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAppRepository, AppRepository>();
        services.AddScoped<ResumeSeeder>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISupportedLanguageRepository, SupportedLanguageRepository>();
        services.AddScoped<IProfileRepository, ProfileRepository>();
        services.AddScoped<IContactRepository, ContactRepository>();
        services.AddScoped<ILanguageRepository, LanguageRepository>();
        services.AddScoped<ISkillRepository, SkillRepository>();
        services.AddScoped<IEducationRepository, EducationRepository>();
        services.AddScoped<IWorkExperienceRepository, WorkExperienceRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IResearchRepository, ResearchRepository>();
        services.AddScoped<IFavoriteBookRepository, FavoriteBookRepository>();
        services.AddScoped<ICertificationRepository, CertificationRepository>();
        services.AddScoped<ICustomSectionRepository, CustomSectionRepository>();
        services.AddScoped<ICustomSectionItemRepository, CustomSectionItemRepository>();

        return services;
    }
}
