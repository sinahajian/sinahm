using sinahm.Domain.Model.Common;

namespace sinahm.Domain.Model.Entities;

public class User : BaseEntity
{
    private string _userName = string.Empty;

    /// <summary>Always stored trimmed and lowercase, so "Sina" and "sina" are the same user.</summary>
    public string UserName
    {
        get => _userName;
        set => _userName = NormalizeUserName(value);
    }

    public string HashedPassword { get; set; } = string.Empty;

    public static string NormalizeUserName(string userName) => userName.Trim().ToLowerInvariant();
}
