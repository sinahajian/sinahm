using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Features.Users.Commands;
using SinaHM.Contracts.Users;
using SinaHM.Presentation.Api.Setup;

namespace SinaHM.Presentation.Api.Endpoints;

internal static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/login", async (LoginRequest request, ICommandHandler<LoginCommand, LoginResponse> handler, CancellationToken ct)
                => Results.Ok(await handler.HandleAsync(new(request), ct)))
            .AllowAnonymous()
            .RequireRateLimiting(SecuritySetup.LoginRateLimitPolicy)
            .WithTags("Auth");

        return app;
    }
}
