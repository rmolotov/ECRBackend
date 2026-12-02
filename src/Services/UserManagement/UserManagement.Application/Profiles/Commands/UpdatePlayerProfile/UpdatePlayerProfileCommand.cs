using System.Text.Json.Serialization;
using MediatR;

namespace UserManagement.Application.Profiles.Commands.UpdatePlayerProfile;

public sealed record UpdatePlayerProfileCommand : IRequest
{
    // Taken from the access token, never from the request body.
    [JsonIgnore]
    public Guid UserId { get; init; }

    public string? NickName { get; init; }

    // null keeps the current avatar, empty string removes it.
    public string? AvatarUrl { get; init; }
}
