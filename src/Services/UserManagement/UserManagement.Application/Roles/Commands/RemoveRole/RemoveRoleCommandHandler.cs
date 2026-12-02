using MediatR;
using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Roles.Commands.RemoveRole;

public class RemoveRoleCommandHandler(IRoleRepository rolesRepository)
    : IRequestHandler<RemoveRoleCommand, IdentityResult>
{
    public Task<IdentityResult> Handle(RemoveRoleCommand request, CancellationToken cancellationToken)
    {
        return rolesRepository.Delete(request.RoleName!, cancellationToken);
    }
}
