using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Users.Commands.RemoveUserRoles;

public record RemoveUserRolesCommand : IRequest<IdentityResult>
{
    public required string UserName { get; init; }

    public string[] RolesNames { get; init; }
}
