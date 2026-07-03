namespace Vivu.Domain.Entities;

public class UserProfile
{
    public Guid UserId { get; set; }
    
    public string? FullName { get; set; }
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }

    public virtual User User { get; set; } = null!;

    public static UserProfile Create(Guid userId, string fullName = null, string avatarUrl = null, string bio = null, DateTime? dateOfBirth = null,
                                        string genDer = null)
    {
        return new UserProfile
        {
            UserId = userId,
            FullName = fullName ?? "user",
            AvatarUrl = avatarUrl,
            Bio = bio,
            DateOfBirth = dateOfBirth,
            Gender = genDer
        };
    }
}
