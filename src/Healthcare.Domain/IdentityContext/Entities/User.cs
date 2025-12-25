using Healthcare.Domain.Common;
using Healthcare.Domain.IdentityContext.ValueObjects;

namespace Healthcare.Domain.IdentityContext.Entities;

/// <summary>
/// User aggregate root in IdentityContext.
/// 
/// DDD Pattern: Aggregate Root
/// - User is the aggregate root for identity management
/// - Encapsulates user identity and authentication data
/// 
/// SOLID Principles:
/// - Single Responsibility: Manages user identity and authentication
/// - Encapsulation: Password hash is protected, only accessible through methods
/// </summary>
public class User : AggregateRoot
{
    /// <summary>
    /// User's email address (unique identifier for login).
    /// </summary>
    public Email Email { get; private set; } = null!;

    /// <summary>
    /// Hashed password (never store plain text passwords).
    /// </summary>
    public string PasswordHash { get; private set; } = string.Empty;

    /// <summary>
    /// User's full name.
    /// </summary>
    public string FullName { get; private set; } = string.Empty;

    /// <summary>
    /// User's role in the system.
    /// </summary>
    public string Role { get; private set; } = string.Empty;

    /// <summary>
    /// Whether the user account is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Refresh token for JWT token refresh mechanism.
    /// </summary>
    public string? RefreshToken { get; private set; }

    /// <summary>
    /// Expiration time for refresh token.
    /// </summary>
    public DateTime? RefreshTokenExpiryTime { get; private set; }

    /// <summary>
    /// Navigation property for user roles (many-to-many relationship).
    /// </summary>
    public ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();

    private User() : base() { }

    /// <summary>
    /// Factory method to create a new user.
    /// 
    /// DDD Pattern: Factory Method
    /// - Encapsulates user creation logic
    /// - Ensures user is created in a valid state
    /// </summary>
    public static User Create(Email email, string passwordHash, string fullName, string role)
    {
        var user = new User
        {
            Email = email,
            PasswordHash = passwordHash,
            FullName = fullName,
            Role = role,
            IsActive = true
        };

        return user;
    }

    /// <summary>
    /// Updates user's password.
    /// 
    /// SOLID: Encapsulation - password update is controlled through method
    /// </summary>
    public void UpdatePassword(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new ArgumentException("Password hash cannot be empty", nameof(newPasswordHash));

        PasswordHash = newPasswordHash;
        MarkAsUpdated();
    }

    /// <summary>
    /// Updates user's refresh token.
    /// </summary>
    public void UpdateRefreshToken(string? refreshToken, DateTime? expiryTime)
    {
        RefreshToken = refreshToken;
        RefreshTokenExpiryTime = expiryTime;
        MarkAsUpdated();
    }

    /// <summary>
    /// Activates the user account.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        MarkAsUpdated();
    }

    /// <summary>
    /// Deactivates the user account.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        MarkAsUpdated();
    }

    /// <summary>
    /// Updates user's profile information.
    /// </summary>
    public void UpdateProfile(string fullName, Email email)
    {
        FullName = fullName;
        Email = email;
        MarkAsUpdated();
    }
}

