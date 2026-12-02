using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Roles.Commands.RemoveRole;

public sealed record RemoveRoleCommand : IRequest<IdentityResult>
{
    public string? RoleName { get; init; }
}
