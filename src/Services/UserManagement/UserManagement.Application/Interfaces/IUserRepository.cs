using Microsoft.AspNetCore.Identity;
using Shared.Application.Models.Common.Responses;
using UserManagement.Application.Users.Queries;
using UserManagement.Application.Users.Responses;

namespace UserManagement.Application.Interfaces;

// Identity accounts live in Persistence (ApplicationUser), so Application works with them through this repository.
public interface IUserRepository
{
    Task<GetPagedResponse<UserResponse>> GetAll(
        GetUsersListQuery query,
        CancellationToken cancellationToken = default);

    Task<UserResponse?> FindByName(string userName, CancellationToken cancellationToken = default);
    Task<UserResponse?> FindById(Guid id, CancellationToken cancellationToken = default);

    Task<(IdentityResult Result, Guid UserId)> Create(
        string userName,
        string? email,
        string password,
        CancellationToken cancellationToken = default);
    
    Task<IdentityResult> UpdateEmail(
        Guid id, 
        string? email, 
        CancellationToken cancellationToken = default);
    
    Task<IdentityResult> ChangePassword(
        Guid id,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default);
    
    Task<IdentityResult> AddToRoles(
        Guid id,
        IEnumerable<string> roleNames,
        CancellationToken cancellationToken = default);
    
    Task<IdentityResult> RemoveFromRoles(
        Guid id,
        IEnumerable<string> roleNames,
        CancellationToken cancellationToken = default);
    
    Task<IdentityResult> Delete(
        Guid id,
        CancellationToken cancellationToken = default);
}
