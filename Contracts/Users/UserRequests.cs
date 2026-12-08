namespace SinaHM.Contracts.Users;

public sealed record CreateUserRequest
{
    public string UserName { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}

public sealed record ChangePasswordRequest
{
    public string CurrentPassword { get; init; } = string.Empty;
    public string NewPassword { get; init; } = string.Empty;
}

public sealed record LoginRequest
{
    public string UserName { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}

/// <summary>An admin account as listed by GET /api/admin/users. Never contains the password hash.</summary>
public sealed record UserDto(int Id, string UserName);

public sealed record LoginResponse
{
    public required string AccessToken { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
    public required string UserName { get; init; }
}
