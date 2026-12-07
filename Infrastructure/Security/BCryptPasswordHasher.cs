using SinaHM.Application.Abstractions.Authentication;

namespace SinaHM.Infrastructure.Security;

public class BCryptPasswordHasher : IPasswordHasher
{
    // 2^12 rounds (~250 ms per hash). Raise it as hardware gets faster;
    // old hashes keep working because the work factor is stored inside each hash.
    private const int WorkFactor = 12;

    public string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);
        return BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
    }

    public bool Verify(string password, string hashedPassword)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hashedPassword))
            return false;

        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            // Stored value is not a valid BCrypt hash.
            return false;
        }
    }
}
