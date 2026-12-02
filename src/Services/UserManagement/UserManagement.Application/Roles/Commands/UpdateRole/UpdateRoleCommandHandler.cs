using MediatR;
using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Common;

namespace UserManagement.Application.Roles.Commands.UpdateRole;

public class UpdateRoleCommandHandler(RoleManager<IdentityRole<Guid>> roleManager)
    : IRequestHandler<UpdateRoleCommand, IdentityResult>
{
    public async Task<IdentityResult> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByNameAsync(request.CurrentRoleName);
        if (role is null)
            return IdentityResults.NotFound("Role", request.CurrentRoleName);

        role.Name = request.NewRoleName;

        return await roleManager.UpdateAsync(role);
    }
}
