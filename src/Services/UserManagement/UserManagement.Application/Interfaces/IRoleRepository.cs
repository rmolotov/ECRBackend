using Microsoft.AspNetCore.Identity;
using Shared.Application.Models.Common.Responses;
using UserManagement.Application.Roles.Queries;

namespace UserManagement.Application.Interfaces;

public interface IRoleRepository
{
    Task<GetPagedResponse<IdentityRole<Guid>>> GetAll(
        GetRolesListQuery query,
        CancellationToken cancellationToken = default);

    Task<IdentityRole<Guid>?> FindByName(
        string roleName,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> FindMissing(
        IReadOnlyCollection<string> roleNames,
        CancellationToken cancellationToken = default);

    Task<IdentityResult> Create(
        string roleName,
        CancellationToken cancellationToken = default);

    Task<IdentityResult> Rename(
        string currentRoleName,
        string newRoleName,
        CancellationToken cancellationToken = default);

    Task<IdentityResult> Delete(
        string roleName,
        CancellationToken cancellationToken = default);
}
