using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shared.Api.Endpoints;
using Shared.Application.Models.Common.Responses;
using UserManagement.Application.Roles.Commands.CreateRole;
using UserManagement.Application.Roles.Commands.RemoveRole;
using UserManagement.Application.Roles.Commands.UpdateRole;
using UserManagement.Application.Roles.Queries;

using static Shared.Api.Constants.Authentication;

namespace UserManagement.Api.Endpoints;

public static class RolesEndpointsExtensions
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public IEndpointRouteBuilder MapRolesEndpoints()
        {
            var group = endpoints
                .MapGroup("api/roles")
                .WithTags("Roles")
                .RequireBearerAuthorization()
                .RequireAuthorization(AuthorizationPolicies.ApiScopePolicy);

            group
                .MapGet(
                    pattern: "",
                    handler: ([AsParameters] GetRoleQuery query,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(query, cancellationToken);
                    })
                .WithName("GetRole")
                .WithSummary("Get role by name")
                .Produces<IdentityRole<Guid>>()
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status404NotFound);

            group
                .MapGet(
                    pattern: "all",
                    handler: ([AsParameters] GetRolesListQuery query,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(query, cancellationToken);
                    })
                .WithName("GetRoles")
                .WithSummary("Get roles page")
                .Produces<GetPagedResponse<IdentityRole<Guid>>>()
                .ProducesValidationProblem();

            group
                .MapPost(
                    pattern: "",
                    handler: ([FromBody] string roleName,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(new CreateRoleCommand { RoleName = roleName }, cancellationToken);
                    })
                .WithName("CreateRole")
                .WithSummary("Create role")
                .Produces<IdentityResult>()
                .ProducesValidationProblem();

            group
                .MapPut(
                    pattern: "",
                    handler: ([FromBody] UpdateRoleCommand command,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(command, cancellationToken);
                    })
                .WithName("UpdateRole")
                .WithSummary("Rename role")
                .Produces<IdentityResult>()
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status404NotFound);

            group
                .MapDelete(
                    pattern: "",
                    handler: ([AsParameters] RemoveRoleCommand command,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(command, cancellationToken);
                    })
                .WithName("RemoveRole")
                .WithSummary("Delete role by name")
                .Produces<IdentityResult>()
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status404NotFound);

            return endpoints;
        }
    }
}
