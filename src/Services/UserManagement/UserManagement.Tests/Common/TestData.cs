using UserManagement.Application.Profiles;
using UserManagement.Core.Entities.Profiles;
using UserManagement.Persistence.Database;
using UserManagement.Persistence.Models;

namespace UserManagement.Tests.Common;

public static class TestData
{
    public static readonly DateTime UtcNow = new(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);

    public static ApplicationUser User(string userName) => new()
    {
        Id = Guid.NewGuid(),
        UserName = userName,
        NormalizedUserName = userName.ToUpperInvariant(),
        SecurityStamp = Guid.NewGuid().ToString()
    };

    public static PlayerProfile Profile(Guid userId, string nickName, string? avatarUrl = null) => new()
    {
        Id = userId,
        NickName = nickName,
        NormalizedNickName = PlayerProfileRules.NormalizeNickName(nickName),
        AvatarUrl = avatarUrl,
        CreatedAt = UtcNow
    };

    // PlayerProfiles.Id is a foreign key to AspNetUsers.Id, so every profile needs an account row.
    public static async Task<PlayerProfile> AddPlayer(
        this UserManagementContext context,
        string nickName,
        string? avatarUrl = null)
    {
        var user = User($"user-{nickName}");
        var profile = Profile(user.Id, nickName, avatarUrl);

        context.Users.Add(user);
        context.PlayerProfiles.Add(profile);
        await context.SaveChangesAsync();

        return profile;
    }
}
