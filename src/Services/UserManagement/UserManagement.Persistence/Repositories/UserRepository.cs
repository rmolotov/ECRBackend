using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.Application.Exceptions;
using UserManagement.Application.Interfaces;
using Shared.Application.Models.Common.Responses;
using UserManagement.Application.Users.Queries;
using UserManagement.Application.Users.Responses;
using UserManagement.Persistence.Models;

namespace UserManagement.Persistence.Repositories;

// UserManager lookups and updates take no cancellation token; there it is accepted for the interface contract only.
public class UserRepository(UserManager<ApplicationUser> userManager) : IUserRepository
{
    public async Task<GetPagedResponse<UserResponse>> GetAll(
        GetUsersListQuery query,
        CancellationToken cancellationToken = default)
    {
        var users = userManager.Users.AsNoTracking();

        var totalResults = await users.LongCountAsync(cancellationToken);
        var results = await users
            .OrderBy(user => user.UserName)
            .ThenBy(user => user.Id)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(user => new UserResponse
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                EmailConfirmed = user.EmailConfirmed
            })
            .ToListAsync(cancellationToken);

        return new GetPagedResponse<UserResponse>
        {
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,

            TotalResults = totalResults,
            TotalPages = (long)Math.Ceiling((double)totalResults / query.PageSize),

            Results = results
        };
    }

    public async Task<UserResponse?> FindByName(string userName, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByNameAsync(userName);

        return user is null ? null : ToResponse(user);
    }

    public async Task<UserResponse?> FindById(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(id.ToString());

        return user is null 
            ? null 
            : ToResponse(user);
    }

    public async Task<(IdentityResult Result, Guid UserId)> Create(
        string userName,
        string? email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = new ApplicationUser
        {
            UserName = userName,
            Email = email
        };

        var result = await userManager.CreateAsync(user, password);

        return (result, user.Id);
    }

    public async Task<IdentityResult> UpdateEmail(
        Guid id,
        string? email,
        CancellationToken cancellationToken = default)
    {
        var user = await GetUser(id);
        user.Email = email ?? user.Email;

        return await userManager.UpdateAsync(user);
    }

    public async Task<IdentityResult> ChangePassword(
        Guid id,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        return await userManager.ChangePasswordAsync(await GetUser(id), currentPassword, newPassword);
    }

    public async Task<IdentityResult> AddToRoles(
        Guid id,
        IEnumerable<string> roleNames,
        CancellationToken cancellationToken = default)
    {
        return await userManager.AddToRolesAsync(await GetUser(id), roleNames);
    }

    public async Task<IdentityResult> RemoveFromRoles(
        Guid id,
        IEnumerable<string> roleNames,
        CancellationToken cancellationToken = default)
    {
        return await userManager.RemoveFromRolesAsync(await GetUser(id), roleNames);
    }

    public async Task<IdentityResult> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        return await userManager.DeleteAsync(await GetUser(id));
    }

    // Callers look the user up first, so this is served from the change tracker without a second query.
    private async Task<ApplicationUser> GetUser(Guid id)
    {
        return await userManager.FindByIdAsync(id.ToString())
               ?? throw new NotFoundException("User", id);
    }

    private static UserResponse ToResponse(ApplicationUser user)
    {
        return new UserResponse
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            EmailConfirmed = user.EmailConfirmed
        };
    }
}
