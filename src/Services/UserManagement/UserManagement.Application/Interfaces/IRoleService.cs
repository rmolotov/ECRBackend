using Microsoft.AspNetCore.Identity;
using Shared.Application.Models.Common.Responses;
using UserManagement.Application.Roles.Queries;

namespace UserManagement.Application.Interfaces;

public interface IRoleService
{
    Task<GetPagedResponse<IdentityRole<Guid>>> GetAll(
        GetRolesListQuery query,
        CancellationToken cancellationToken = default);
}
