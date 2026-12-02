using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.Application.Models.Common.Responses;
using UserManagement.Application.Common;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Roles.Queries;

namespace UserManagement.Persistence.Repositories;

// RoleManager takes no cancellation token; outside GetAll it is accepted for the interface contract only.
public class RoleRepository(RoleManager<IdentityRole<Guid>> roleManager) : IRoleRepository
{
    public async Task<GetPagedResponse<IdentityRole<Guid>>> GetAll(
        GetRolesListQuery query,
        CancellationToken cancellationToken)
    {
        var roles = roleManager.Roles.AsNoTracking();

        var totalResults = await roles.LongCountAsync(cancellationToken);
        var results = await roles
            .OrderBy(role => role.Name)
            .ThenBy(role => role.Id)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new GetPagedResponse<IdentityRole<Guid>>
        {
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,

            TotalResults = totalResults,
            TotalPages = (long)Math.Ceiling((double)totalResults / query.PageSize),

            Results = results
        };
    }

    public Task<IdentityRole<Guid>?> FindByName(
        string roleName,
        CancellationToken cancellationToken)
    {
        return roleManager.FindByNameAsync(roleName);
    }

    public Task<IdentityResult> Create(
        string roleName,
        CancellationToken cancellationToken)
    {
        return roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
    }

    public async Task<IdentityResult> Rename(
        string currentRoleName,
        string newRoleName,
        CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByNameAsync(currentRoleName);
        if (role is null)
            return IdentityResults.NotFound("Role", currentRoleName);

        role.Name = newRoleName;

        return await roleManager.UpdateAsync(role);
    }

    public async Task<IdentityResult> Delete(
        string roleName,
        CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByNameAsync(roleName);
        if (role is null)
            return IdentityResults.NotFound("Role", roleName);

        return await roleManager.DeleteAsync(role);
    }
}
