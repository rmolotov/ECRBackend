using MediatR;
using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Roles.Commands.CreateRole;

public class CreateRoleCommandHandler(IRoleRepository rolesRepository)
    : IRequestHandler<CreateRoleCommand, IdentityResult>
{
    public Task<IdentityResult> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        return rolesRepository.Create(request.RoleName, cancellationToken);
    }
}
