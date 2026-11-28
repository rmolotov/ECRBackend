using MediatR;
using UserManagement.Application.Profiles.Responses;

namespace UserManagement.Application.Profiles.Queries;

public record GetPlayerProfileByNickNameQuery(string NickName) : IRequest<PlayerProfileResponse>
{
}
