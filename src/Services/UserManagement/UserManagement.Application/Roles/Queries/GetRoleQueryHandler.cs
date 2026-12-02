using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Application.Exceptions;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Roles.Queries;

public class GetRoleQueryHandler(IRoleRepository rolesRepository)
    : IRequestHandler<GetRoleQuery, IdentityRole<Guid>>
{
    public async Task<IdentityRole<Guid>> Handle(GetRoleQuery request, CancellationToken cancellationToken)
    {
        var roleName = request.RoleName!;

        return await rolesRepository.FindByName(roleName, cancellationToken)
               ?? throw new NotFoundException("Role", roleName);
    }
}
