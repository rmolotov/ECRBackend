using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Users.Commands.UpdateUserRoles;

public sealed record UpdateUserRolesCommand : IRequest<IdentityResult>
{
    public required string UserName { get; init; }

    public string[]? RolesToAdd { get; init; }
    public string[]? RolesToRemove { get; init; }
}
