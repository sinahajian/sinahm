using System.ComponentModel.DataAnnotations;

namespace SinaHM.Infrastructure.Authentication;

/// <summary>Bound from the "Jwt" section of the configuration.</summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    /// <summary>
    /// HMAC-SHA256 signing key, at least 32 characters. Never put the real key in appsettings.json:
    /// use user-secrets in development and an environment variable (Jwt__Key) in production.
    /// </summary>
    [Required, MinLength(32)]
    public string Key { get; init; } = string.Empty;

    [Range(1, 24 * 60)]
    public int ExpiresInMinutes { get; init; } = 60;
}
