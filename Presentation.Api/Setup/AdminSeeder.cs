using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Features.Users.Commands;
using SinaHM.Contracts.Users;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Presentation.Api.Setup;

internal static class AdminSeeder
{
    /// <summary>
    /// Creating users needs a login, so the very first user can't be created through the API.
    /// If "AdminSeed:UserName" and "AdminSeed:Password" are configured (use user-secrets)
    /// and there are no users yet, this creates that user at startup.
    /// </summary>
    public static async Task SeedAdminUserAsync(this WebApplication app)
    {
        var userName = app.Configuration["AdminSeed:UserName"];
        var password = app.Configuration["AdminSeed:Password"];
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            return;

        await using var scope = app.Services.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        if (await users.CountAsync() > 0)
            return;

        var createUser = scope.ServiceProvider.GetRequiredService<ICommandHandler<CreateUserCommand, int>>();
        await createUser.HandleAsync(new CreateUserCommand(new CreateUserRequest { UserName = userName, Password = password }));
        app.Logger.LogInformation("Created the first admin user '{UserName}'.", userName);
    }
}
