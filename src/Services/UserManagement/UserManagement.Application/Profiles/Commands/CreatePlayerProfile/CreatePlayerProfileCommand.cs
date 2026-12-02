using MediatR;

namespace UserManagement.Application.Profiles.Commands.CreatePlayerProfile;

public sealed record CreatePlayerProfileCommand : IRequest
{
    public required Guid UserId { get; init; }
    public required string NickName { get; init; }
}
