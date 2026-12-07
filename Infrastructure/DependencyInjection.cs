using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SinaHM.Application.Abstractions.Authentication;
using SinaHM.Infrastructure.Authentication;
using SinaHM.Infrastructure.Security;

namespace SinaHM.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registers password hashing and JWT creation. Fails at startup if the "Jwt" section is invalid.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<ITokenGenerator, JwtTokenGenerator>();

        return services;
    }
}
