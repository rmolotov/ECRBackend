using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Users.Commands.AddUserRoles;

public record AddUserRolesCommand : IRequest<IdentityResult>
{
    public required string UserName { get; init; }

    public string[] RolesNames { get; init; }
}
