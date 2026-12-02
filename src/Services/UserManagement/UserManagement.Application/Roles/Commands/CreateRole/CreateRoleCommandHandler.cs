using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Roles.Commands.CreateRole;

public class CreateRoleCommandHandler(RoleManager<IdentityRole<Guid>> roleManager)
    : IRequestHandler<CreateRoleCommand, IdentityResult>
{
    public Task<IdentityResult> Handle(CreateRoleCommand request, CancellationToken cancellationToken) =>
        roleManager.CreateAsync(new IdentityRole<Guid>(request.RoleName));
}
