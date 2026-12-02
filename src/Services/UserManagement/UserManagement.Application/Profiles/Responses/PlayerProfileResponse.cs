using UserManagement.Core.Entities.Profiles;

namespace UserManagement.Application.Profiles.Responses;

public sealed record PlayerProfileResponse
{
    public Guid Id { get; init; }
    public required string NickName { get; init; }
    public string? AvatarUrl { get; init; }
    public DateTime CreatedAt { get; init; }

    public static PlayerProfileResponse FromEntity(PlayerProfile profile)
    {
        return new PlayerProfileResponse
        {
            Id = profile.Id,
            NickName = profile.NickName,
            AvatarUrl = profile.AvatarUrl,
            CreatedAt = profile.CreatedAt
        };
    }
}
