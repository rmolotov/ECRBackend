using MediatR;
using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Roles.Commands.UpdateRole;

public class UpdateRoleCommandHandler(IRoleRepository rolesRepository)
    : IRequestHandler<UpdateRoleCommand, IdentityResult>
{
    public Task<IdentityResult> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        return rolesRepository.Rename(request.CurrentRoleName, request.NewRoleName, cancellationToken);
    }
}
