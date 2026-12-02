using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Roles.Queries;

public record GetRoleQuery(string? RoleName) : IRequest<IdentityRole<Guid>>
{
}