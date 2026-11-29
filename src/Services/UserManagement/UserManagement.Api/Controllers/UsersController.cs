using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shared.Api.Services.CurrentUserService;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Profiles;
using UserManagement.Application.Profiles.Commands.CreatePlayerProfile;
using UserManagement.Application.Profiles.Commands.UpdatePlayerProfile;
using UserManagement.Application.Profiles.Queries;
using UserManagement.Application.Profiles.Responses;
using UserManagement.Application.Users.Commands.CreateUser;
using UserManagement.Application.Users.Commands.UpdateUser;
using UserManagement.Application.Users.Responses;
using UserManagement.Persistence.Identity;

using static Shared.Api.Constants.Authentication;

namespace UserManagement.Api.Controllers;

[ApiController]
[ApiVersion("1")]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = "Bearer")]
public class UsersController(
    UserManager<ApplicationUser> userManager,
    IUserManagementContext dbContext,
    IMediator mediator,
    ICurrentUserService currentUserService) : ControllerBase
{
    [Authorize(Policy = AuthorizationPolicies.ApiScopePolicy)]
    [HttpGet]
    public async Task<ActionResult<UserResponse>> Get(string username)
    {
        var user = await userManager.FindByNameAsync(username);

        return user is null
            ? NotFound()
            : ToResponse(user);
    }

    [Authorize(Policy = AuthorizationPolicies.UserScopePolicy)]
    [HttpGet("me")]
    public async Task<ActionResult<UserResponse>> GetCurrent()
    {
        var currentUser = await userManager.GetUserAsync(User);

        return currentUser is null
            ? NotFound()
            : ToResponse(currentUser);
    }

    [Authorize(Policy = AuthorizationPolicies.UserScopePolicy)]
    [HttpDelete("me")]
    public async Task<ActionResult<IdentityResult>> RemoveCurrent()
    {
        var currentUser = await userManager.GetUserAsync(User);

        return currentUser is null
            ? NotFound()
            : await userManager.DeleteAsync(currentUser);
    }

    [Authorize(Policy = AuthorizationPolicies.ApiScopePolicy)]
    [HttpGet("all")]
    public IEnumerable<UserResponse> GetAll()
    {
        return userManager.Users.AsEnumerable().Select(ToResponse);
    }

    [Authorize(Policy = AuthorizationPolicies.ApiScopePolicy)]
    [HttpPost]
    public async Task<IdentityResult> Add([FromBody] CreateUserCommand command, CancellationToken cancellationToken)
    {
        // Account and profile are created atomically: a taken nickname rolls the account back.
        await using var transaction = await dbContext.BeginTransaction(cancellationToken);

        try
        {
            var user = new ApplicationUser
            {
                UserName = command.UserName,
                Email = command.Email
            };

            var result = await userManager.CreateAsync(user, command.Password);
            if (!result.Succeeded)
            {
                await transaction.Rollback(cancellationToken);
                return result;
            }

            await mediator.Send(new CreatePlayerProfileCommand
            {
                UserId = user.Id,
                NickName = command.NickName ?? PlayerProfileRules.GenerateDefaultNickName(user.Id)
            }, cancellationToken);

            await transaction.Commit(cancellationToken);

            return result;
        }
        catch
        {
            // Without the request token: a cancelled request must still be rolled back.
            await transaction.Rollback(cancellationToken);
            throw;
        }
    }

    [Authorize(Policy = AuthorizationPolicies.UserScopePolicy)]
    [HttpPut]
    public async Task<IdentityResult> Update([FromBody] UpdateUserCommand command)
    {
        var targetUser = await userManager.FindByNameAsync(command.UserName);

        if (targetUser is null)
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = $"User {command.UserName} not found"
                });
        }

        targetUser.Email = command.Email ?? targetUser.Email;

        return await userManager.UpdateAsync(targetUser);
    }

    [Authorize(Policy = AuthorizationPolicies.ApiScopePolicy)]
    [HttpDelete]
    public async Task<IdentityResult> Remove([FromBody] string userName)
    {
        var targetUser = await userManager.FindByNameAsync(userName);

        if (targetUser is null)
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = $"User {userName} not found"
                });
        }

        return await userManager.DeleteAsync(targetUser);
    }

    [Authorize(Policy = AuthorizationPolicies.ApiScopePolicy)]
    [HttpPut("changePassword")]
    public async Task<IdentityResult> ChangePassword([FromBody] UpdatePasswordCommand command)
    {
        var targetUser = await userManager.FindByNameAsync(command.UserName);

        if (targetUser is null)
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = $"User {command.UserName} not found"
                });
        }

        return await userManager.ChangePasswordAsync(
            targetUser,
            command.CurrentPassword,
            command.NewPassword
        );
    }

    [Authorize(Policy = AuthorizationPolicies.ApiScopePolicy)]
    [HttpPut("addRoles")]
    public async Task<IdentityResult> AddRoles([FromBody] UpdateUserRolesCommand command)
    {
        var targetUser = await userManager.FindByNameAsync(command.UserName);

        if (targetUser is null)
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = $"User {command.UserName} not found"
                });
        }

        return await userManager.AddToRolesAsync(
            targetUser,
            command.RolesNames);
    }

    [Authorize(Policy = AuthorizationPolicies.ApiScopePolicy)]
    [HttpPut("removeRoles")]
    public async Task<IdentityResult> RemoveRoles([FromBody] UpdateUserRolesCommand command)
    {
        var targetUser = await userManager.FindByNameAsync(command.UserName);

        if (targetUser is null)
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = $"User {command.UserName} not found"
                });
        }

        return await userManager.RemoveFromRolesAsync(
            targetUser,
            command.RolesNames);
    }

    [Authorize(Policy = AuthorizationPolicies.UserScopePolicy)]
    [HttpGet("me/profile")]
    public async Task<ActionResult<PlayerProfileResponse>> GetCurrentProfile()
    {
        return await mediator.Send(new GetPlayerProfileQuery(currentUserService.UserId));
    }

    [Authorize(Policy = AuthorizationPolicies.UserScopePolicy)]
    [HttpPut("me/profile")]
    public async Task<ActionResult> UpdateCurrentProfile([FromBody] UpdatePlayerProfileCommand command)
    {
        await mediator.Send(command with { UserId = currentUserService.UserId });

        return NoContent();
    }

    [Authorize(Policy = AuthorizationPolicies.UserScopePolicy)]
    [HttpGet("{id:guid}/profile")]
    public async Task<ActionResult<PlayerProfileResponse>> GetProfile(Guid id)
    {
        return await mediator.Send(new GetPlayerProfileQuery(id));
    }

    [Authorize(Policy = AuthorizationPolicies.UserScopePolicy)]
    [HttpGet("profile")]
    public async Task<ActionResult<PlayerProfileResponse>> GetProfileByNickName([FromQuery] string nickName)
    {
        return await mediator.Send(new GetPlayerProfileByNickNameQuery(nickName));
    }

    private static UserResponse ToResponse(ApplicationUser user) => new()
    {
        Id = user.Id,
        UserName = user.UserName,
        Email = user.Email,
        EmailConfirmed = user.EmailConfirmed
    };
}
