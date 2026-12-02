using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Roles.Commands.CreateRole;

public sealed record CreateRoleCommand : IRequest<IdentityResult>
{
    public required string RoleName { get; init; }
}
