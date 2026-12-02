using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Roles.Commands.RemoveRole;

public record RemoveRoleCommand(string? RoleName) : IRequest<IdentityResult>
{
}