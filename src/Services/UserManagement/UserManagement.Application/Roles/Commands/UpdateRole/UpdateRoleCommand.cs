using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Roles.Commands.UpdateRole;

public sealed record UpdateRoleCommand : IRequest<IdentityResult>
{
    public required string CurrentRoleName { get; init; }
    public required string NewRoleName { get; init; }
}
