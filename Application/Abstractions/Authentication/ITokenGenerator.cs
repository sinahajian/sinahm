using SinaHM.Domain.Entities;

namespace SinaHM.Application.Abstractions.Authentication;

/// <summary>
/// Creates an access token for a logged-in user. Implemented in the Infrastructure layer
/// (e.g. a JWT signed with a secret key from configuration).
/// </summary>
public interface ITokenGenerator
{
    AccessToken Generate(User user);
}

public sealed record AccessToken(string Token, DateTimeOffset ExpiresAt);
