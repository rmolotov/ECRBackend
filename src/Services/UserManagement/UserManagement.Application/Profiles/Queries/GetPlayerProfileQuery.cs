using MediatR;
using UserManagement.Application.Profiles.Responses;

namespace UserManagement.Application.Profiles.Queries;

public sealed record GetPlayerProfileQuery : IRequest<PlayerProfileResponse>
{
    public Guid Id { get; init; }
}
