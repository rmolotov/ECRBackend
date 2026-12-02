using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shared.Api.Endpoints;
using Shared.Api.Services.CurrentUserService;
using Shared.Application.Models.Common.Responses;
using UserManagement.Application.Users.Commands.AddUserRoles;
using UserManagement.Application.Users.Commands.CreateUser;
using UserManagement.Application.Users.Commands.RemoveUser;
using UserManagement.Application.Users.Commands.RemoveUserById;
using UserManagement.Application.Users.Commands.RemoveUserRoles;
using UserManagement.Application.Users.Commands.UpdatePassword;
using UserManagement.Application.Users.Commands.UpdateUser;
using UserManagement.Application.Users.Queries;
using UserManagement.Application.Users.Responses;

using static Shared.Api.Constants.Authentication;

namespace UserManagement.Api.Endpoints;

public static class UsersEndpointsExtensions
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public IEndpointRouteBuilder MapUsersEndpoints()
        {
            var group = endpoints
                .MapGroup("api/users")
                .WithTags("Users")
                .RequireBearerAuthorization();

            group
                .MapGet(
                    pattern: "",
                    handler: ([AsParameters] GetUserQuery query,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(query, cancellationToken);
                    })
                .RequireAuthorization(AuthorizationPolicies.ApiScopePolicy)
                .WithName("GetUser")
                .WithSummary("Get user by name")
                .Produces<UserResponse>()
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status404NotFound);

            group
                .MapGet(
                    pattern: "me",
                    handler: (ICurrentUserService currentUserService,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(new GetUserByIdQuery(currentUserService.UserId), cancellationToken);
                    })
                .RequireAuthorization(AuthorizationPolicies.UserScopePolicy)
                .WithName("GetCurrentUser")
                .WithSummary("Get current user")
                .Produces<UserResponse>()
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status404NotFound);

            group
                .MapDelete(
                    pattern: "me",
                    handler: (ICurrentUserService currentUserService,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(new RemoveUserByIdCommand(currentUserService.UserId), cancellationToken);
                    })
                .RequireAuthorization(AuthorizationPolicies.UserScopePolicy)
                .WithName("RemoveCurrentUser")
                .WithSummary("Delete current user")
                .Produces<IdentityResult>()
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status404NotFound);

            group
                .MapGet(
                    pattern: "all",
                    handler: ([AsParameters] GetUsersListQuery query,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(query, cancellationToken);
                    })
                .RequireAuthorization(AuthorizationPolicies.ApiScopePolicy)
                .WithName("GetUsers")
                .WithSummary("Get users page")
                .Produces<GetPagedResponse<UserResponse>>()
                .ProducesValidationProblem();

            group
                .MapPost(
                    pattern: "",
                    handler: ([FromBody] CreateUserCommand command,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(command, cancellationToken);
                    })
                .RequireAuthorization(AuthorizationPolicies.ApiScopePolicy)
                .WithName("CreateUser")
                .WithSummary("Create user with player profile")
                .Produces<IdentityResult>()
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status409Conflict);

            group
                .MapPut(
                    pattern: "",
                    handler: ([FromBody] UpdateUserCommand command,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(command, cancellationToken);
                    })
                .RequireAuthorization(AuthorizationPolicies.ApiScopePolicy)
                .WithName("UpdateUser")
                .WithSummary("Update user")
                .Produces<IdentityResult>()
                .ProducesValidationProblem();

            group
                .MapDelete(
                    pattern: "",
                    handler: ([AsParameters] RemoveUserCommand command,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(command, cancellationToken);
                    })
                .RequireAuthorization(AuthorizationPolicies.ApiScopePolicy)
                .WithName("RemoveUser")
                .WithSummary("Delete user by name")
                .Produces<IdentityResult>()
                .ProducesValidationProblem();

            group
                .MapPut(
                    pattern: "changePassword",
                    handler: ([FromBody] UpdatePasswordCommand command,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(command, cancellationToken);
                    })
                .RequireAuthorization(AuthorizationPolicies.ApiScopePolicy)
                .WithName("ChangePassword")
                .WithSummary("Change user password")
                .Produces<IdentityResult>()
                .ProducesValidationProblem();

            group
                .MapPut(
                    pattern: "addRoles",
                    handler: ([FromBody] AddUserRolesCommand command,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(command, cancellationToken);
                    })
                .RequireAuthorization(AuthorizationPolicies.ApiScopePolicy)
                .WithName("AddRoles")
                .WithSummary("Add roles to user")
                .Produces<IdentityResult>()
                .ProducesValidationProblem();

            group
                .MapPut(
                    pattern: "removeRoles",
                    handler: ([FromBody] RemoveUserRolesCommand command,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(command, cancellationToken);
                    })
                .RequireAuthorization(AuthorizationPolicies.ApiScopePolicy)
                .WithName("RemoveRoles")
                .WithSummary("Remove roles from user")
                .Produces<IdentityResult>()
                .ProducesValidationProblem();

            return endpoints;
        }
    }
}
