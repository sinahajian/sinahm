using SinaHM.Application.Common.Validation;

namespace SinaHM.Application.Features.Users.Commands;

internal static class PasswordRules
{
    public const int MinLength = 8;

    public static void Validate(string? password, string field, ValidationBuilder v)
    {
        if (string.IsNullOrEmpty(password) || password.Length < MinLength)
            v.Add(field, $"Must be at least {MinLength} characters.");
    }
}
