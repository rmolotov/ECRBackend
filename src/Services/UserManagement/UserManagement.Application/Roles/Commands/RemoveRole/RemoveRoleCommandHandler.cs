using MediatR;
using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Common;

namespace UserManagement.Application.Roles.Commands.RemoveRole;

public class RemoveRoleCommandHandler(RoleManager<IdentityRole<Guid>> roleManager)
    : IRequestHandler<RemoveRoleCommand, IdentityResult>
{
    public async Task<IdentityResult> Handle(RemoveRoleCommand request, CancellationToken cancellationToken)
    {
        var roleName = request.RoleName!;
        var role = await roleManager.FindByNameAsync(roleName);

        return role is null
            ? IdentityResults.NotFound("Role", roleName)
            : await roleManager.DeleteAsync(role);
    }
}
