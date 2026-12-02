using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Roles.Commands.CreateRole;

public record CreateRoleCommand(string RoleName) : IRequest<IdentityResult>
{
}