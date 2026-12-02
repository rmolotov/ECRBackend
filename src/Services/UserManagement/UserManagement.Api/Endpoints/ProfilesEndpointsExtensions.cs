using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Api.Endpoints;
using Shared.Api.Services.CurrentUserService;
using UserManagement.Application.Profiles.Commands.UpdatePlayerProfile;
using UserManagement.Application.Profiles.Queries;
using UserManagement.Application.Profiles.Responses;

using static Shared.Api.Constants.Authentication;

namespace UserManagement.Api.Endpoints;

public static class ProfilesEndpointsExtensions
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public IEndpointRouteBuilder MapProfilesEndpoints()
        {
            var group = endpoints
                .MapGroup("api/users")
                .WithTags("Profiles")
                .RequireBearerAuthorization()
                .RequireAuthorization(AuthorizationPolicies.UserScopePolicy);

            group
                .MapGet(
                    pattern: "me/profile",
                    handler: (ICurrentUserService currentUserService,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(new GetPlayerProfileQuery { Id = currentUserService.UserId }, cancellationToken);
                    })
                .WithName("GetCurrentProfile")
                .WithSummary("Get current player profile")
                .Produces<PlayerProfileResponse>()
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status404NotFound);

            group
                .MapPut(
                    pattern: "me/profile",
                    handler: async ([FromBody] UpdatePlayerProfileCommand command,
                        ICurrentUserService currentUserService,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        await sender.Send(command with { UserId = currentUserService.UserId }, cancellationToken);

                        return Results.NoContent();
                    })
                .WithName("UpdateCurrentProfile")
                .WithSummary("Update current player profile")
                .Produces(StatusCodes.Status204NoContent)
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict);

            group
                .MapGet(
                    pattern: "{id:guid}/profile",
                    handler: (Guid id,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(new GetPlayerProfileQuery { Id = id }, cancellationToken);
                    })
                .WithName("GetProfile")
                .WithSummary("Get player profile by user id")
                .Produces<PlayerProfileResponse>()
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status404NotFound);

            group
                .MapGet(
                    pattern: "profile",
                    handler: ([AsParameters] GetPlayerProfileByNickNameQuery query,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        return sender.Send(query, cancellationToken);
                    })
                .WithName("GetProfileByNickName")
                .WithSummary("Get player profile by nickname")
                .Produces<PlayerProfileResponse>()
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status404NotFound);

            return endpoints;
        }
    }
}
