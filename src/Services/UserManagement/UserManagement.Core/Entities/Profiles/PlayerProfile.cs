namespace UserManagement.Core.Entities.Profiles;

public class PlayerProfile
{
    // Same value as the Identity account id: one account - one profile.
    public Guid Id { get; set; }
    public string NickName { get; set; } = null!;
    public string NormalizedNickName { get; set; } = null!;
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}
