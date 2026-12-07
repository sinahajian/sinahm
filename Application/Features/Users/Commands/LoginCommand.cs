using SinaHM.Application.Abstractions.Authentication;
using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Common.Validation;
using SinaHM.Contracts.Users;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Users.Commands;

/// <summary>
/// Checks user name and password and returns an access token.
/// Throws <see cref="UnauthorizedException"/> (→ 401) for a wrong user name or password.
/// </summary>
public sealed record LoginCommand(LoginRequest Request) : ICommand<LoginResponse>;

internal sealed class LoginCommandHandler(IUserRepository users, IPasswordHasher passwordHasher, ITokenGenerator tokenGenerator)
    : ICommandHandler<LoginCommand, LoginResponse>
{
    // Same message for both cases, so nobody can find out which user names exist.
    private const string InvalidCredentials = "Wrong user name or password.";

    public async Task<LoginResponse> HandleAsync(LoginCommand command, CancellationToken cancellationToken = default)
    {
        var request = command.Request;

        var v = new ValidationBuilder();
        v.Required(request.UserName, nameof(request.UserName));
        v.Required(request.Password, nameof(request.Password));
        v.ThrowIfInvalid();

        var user = await users.GetByUserNameAsync(request.UserName, cancellationToken);
        if (user is null)
        {
            // Spend the same time as a real check, so response time doesn't reveal that the user doesn't exist.
            passwordHasher.Hash(request.Password);
            throw new UnauthorizedException(InvalidCredentials);
        }

        if (!passwordHasher.Verify(request.Password, user.HashedPassword))
            throw new UnauthorizedException(InvalidCredentials);

        var token = tokenGenerator.Generate(user);
        return new LoginResponse
        {
            AccessToken = token.Token,
            ExpiresAt = token.ExpiresAt,
            UserName = user.UserName,
        };
    }
}
