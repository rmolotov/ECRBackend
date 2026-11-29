namespace UserManagement.Core.Entities.Profiles;

public record PlayerProfile
{
    public Guid Id { get; init; }
    public string NickName { get; set; } = null!;
    public string NormalizedNickName { get; set; } = null!;
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; init; }
}
