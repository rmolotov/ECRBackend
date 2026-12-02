using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.Application.Models.Common.Responses;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Roles.Queries;

namespace UserManagement.Persistence.Identity;

public class RoleService(RoleManager<IdentityRole<Guid>> roleManager) : IRoleService
{
    public async Task<GetPagedResponse<IdentityRole<Guid>>> GetAll(
        GetRolesListQuery query,
        CancellationToken cancellationToken = default)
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
}
