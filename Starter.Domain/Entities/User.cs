// Starter.Domain/Entities/User.cs
using Starter.Domain.Enums;

namespace Starter.Domain.Entities;

public class User : BaseEntity
{
    public string Username { get; private set; } = string.Empty;
    public string HashedPassword { get; private set; } = string.Empty;
    public UserRole Role { get; private set; } = UserRole.User;

    private User() {}

    public static User Register(string username, string hashedPassword, UserRole role = UserRole.User)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username is required.");
        if (string.IsNullOrWhiteSpace(hashedPassword))
            throw new ArgumentException("Password is required.");

        return new User
        {
            Username       = username.Trim(),
            HashedPassword = hashedPassword,
            Role           = role
        };
    }
}
