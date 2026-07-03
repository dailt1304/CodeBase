using Vivu.Domain.Enums;
using Vivu.Domain.Shared;

namespace Vivu.Domain.Entities;

public class User : Entity<Guid>
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsEmailVerified { get; set; }
    public string Status { get; set; } = "active";
    public DateTime? LastLoginAt { get; set; }

    public virtual UserProfile? UserProfile { get; set; }
    public virtual UserSettings? UserSettings { get; set; }
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    private User()
    {
        UserRoles = new List<UserRole>();
    }

    public static User Create(string email, string passwordHash, string? phone = null,
                               string fullName = null, string avatarUrl = null, string bio = null, DateTime? dateOfBirth = null, string gender = null)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required", nameof(email));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash is required", nameof(passwordHash));
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Email = email,
            PasswordHash = passwordHash,
            Phone = phone,
            Status = "active",
            IsEmailVerified = false,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
        };
        user.UserProfile = UserProfile.Create(user.Id, fullName, avatarUrl, bio, dateOfBirth, gender);
        return user;
    }

    public void VerifyEmail()
    {
        IsEmailVerified = true;
        ModifiedDate = DateTime.UtcNow;
    }

    public void UpdatePassword(string hash)
    {
        PasswordHash = hash;
        ModifiedDate = DateTime.UtcNow;
    }

    public void Ban()
    {
        Status = "banned";
        ModifiedDate = DateTime.UtcNow;
    }

    public bool IsBanned()
    {
        return Status == "banned";
    }

    public void AssignRole(Guid roleId)
    {
        if (UserRoles.Any(ur => ur.RoleId == roleId))
            return; 

        UserRoles.Add(new UserRole
        {
            UserId = Id,
            RoleId = roleId
        });
    }

    public void RemoveRole(Guid roleId)
    {
        var userRole = UserRoles.FirstOrDefault(ur => ur.RoleId == roleId);
        if (userRole != null)
            UserRoles.Remove(userRole);
    }

    public bool HasRole(string roleName)
    {
        return UserRoles.Any(ur => ur.Role.RoleName == roleName.ToUpper());
    }

    public void UpdateLastLogin()
    {
        LastLoginAt = DateTime.UtcNow;
    }
}
