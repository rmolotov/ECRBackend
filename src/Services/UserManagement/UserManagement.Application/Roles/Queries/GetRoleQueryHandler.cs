using MediatR;
using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Common.Exceptions;

namespace UserManagement.Application.Roles.Queries;

public class GetRoleQueryHandler(RoleManager<IdentityRole<Guid>> roleManager)
    : IRequestHandler<GetRoleQuery, IdentityRole<Guid>>
{
    public async Task<IdentityRole<Guid>> Handle(GetRoleQuery request, CancellationToken cancellationToken)
    {
        var roleName = request.RoleName!;

        return await roleManager.FindByNameAsync(roleName)
               ?? throw new NotFoundException("Role", roleName);
    }
}
