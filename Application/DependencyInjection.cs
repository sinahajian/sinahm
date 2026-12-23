using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Writing;

namespace SinaHM.Application;

public static class DependencyInjection
{
    private static readonly Type[] ScannedInterfaces =
    [
        typeof(IQueryHandler<,>),
        typeof(ICommandHandler<>),
        typeof(ICommandHandler<,>),
        typeof(IEntityWriter<,>),
    ];

    /// <summary>Registers every query handler, command handler and entity writer in this assembly as scoped.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var handlerTypes = typeof(DependencyInjection).Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false });

        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<TranslationService>();
        services.AddScoped<Features.Apps.IAppService, Features.Apps.AppService>();

        foreach (var type in handlerTypes)
        {
            foreach (var iface in type.GetInterfaces()
                         .Where(i => i.IsGenericType && ScannedInterfaces.Contains(i.GetGenericTypeDefinition())))
            {
                services.AddScoped(iface, type);
            }
        }

        return services;
    }
}
