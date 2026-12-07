namespace SinaHM.Application.Abstractions.Authentication;

/// <summary>
/// Hashes and verifies passwords. Implemented in the Infrastructure layer
/// (e.g. with ASP.NET Core Identity's PasswordHasher, BCrypt or Argon2).
/// </summary>
public interface IPasswordHasher
{
    /// <summary>Returns a salted hash to store in User.HashedPassword.</summary>
    string Hash(string password);

    /// <summary>True if <paramref name="password"/> matches <paramref name="hashedPassword"/>.</summary>
    bool Verify(string password, string hashedPassword);
}
