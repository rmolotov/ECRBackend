using MediatR;
using UserManagement.Application.Profiles.Responses;

namespace UserManagement.Application.Profiles.Queries;

public sealed record GetPlayerProfileByNickNameQuery : IRequest<PlayerProfileResponse>
{
    public required string NickName { get; init; }
}
