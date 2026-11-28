using MediatR;
using UserManagement.Application.Profiles.Responses;

namespace UserManagement.Application.Profiles.Queries;

public record GetPlayerProfileQuery(Guid Id) : IRequest<PlayerProfileResponse>
{
}
