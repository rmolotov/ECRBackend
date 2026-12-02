using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Roles.Queries;

public sealed record GetRoleQuery : IRequest<IdentityRole<Guid>>
{
    public string? RoleName { get; init; }
}
