using System.Text.RegularExpressions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UserManagement.Application.Common.Exceptions;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Profiles;

public static partial class PlayerProfileRules
{
    public static string GenerateDefaultNickName(Guid userId)
    {
        return $"Player{userId:N}"[..14];
    }

    public static string NormalizeNickName(string nickName)
    {
        return nickName.ToLowerInvariant();
    }

    public static IRuleBuilderOptions<T, string?> ValidNickName<T>(this IRuleBuilder<T, string?> rule)
    {
        return rule
            .Must(IsValidNickName)
            .WithMessage(
                string.Format(
                    "Nickname must be {0}-{1} characters long and contain only latin letters, digits, '-' and '_'",
                    Constants.PlayerProfile.NickName.MinLength, 
                    Constants.PlayerProfile.NickName.MaxLength));
    }

    public static IRuleBuilderOptions<T, string?> ValidAvatarUrl<T>(this IRuleBuilder<T, string?> rule)
    {
        return rule
            .Must(IsValidAvatarUrl)
            .WithMessage(
                string.Format("Avatar must be an absolute http(s) url up to {0} characters",
                    Constants.PlayerProfile.AvatarUrl.MaxLength));
    }


    // Fast, friendly check; the unique index on NormalizedNickName is the real guarantee under races.
    public static async Task EnsureNickNameIsFree(
        this IUserManagementContext dbContext,
        string nickName,
        Guid ownerId,
        CancellationToken cancellationToken)
    {
        var normalized = NormalizeNickName(nickName);
        var taken = await dbContext.PlayerProfiles.AnyAsync(
            profile => profile.NormalizedNickName == normalized && profile.Id != ownerId,
            cancellationToken);

        if (taken)
            throw new ConflictException($"Nickname {nickName} is already taken");
    }

    private static bool IsValidNickName(string? nickName) =>
        nickName is { Length: >= Constants.PlayerProfile.NickName.MinLength and <= Constants.PlayerProfile.NickName.MaxLength }
        && NickNameRegex().IsMatch(nickName);

    private static bool IsValidAvatarUrl(string? avatarUrl) =>
        string.IsNullOrEmpty(avatarUrl)
        || (avatarUrl.Length <= Constants.PlayerProfile.AvatarUrl.MaxLength
            && Uri.TryCreate(avatarUrl, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp));

    // \z instead of $: $ also matches before a trailing "\n".
    [GeneratedRegex(@"^[a-zA-Z0-9_-]+\z")]
    private static partial Regex NickNameRegex();
}
