using System.Net;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Application.Exceptions;
using Shared.Application.Models.Common.Responses;
using UserManagement.Application.Users.Commands.CreateUser;
using UserManagement.Application.Users.Commands.RemoveUser;
using UserManagement.Application.Users.Commands.UpdatePassword;
using UserManagement.Application.Users.Commands.UpdateUser;
using UserManagement.Application.Users.Commands.UpdateUserRoles;
using UserManagement.Application.Users.Queries;
using UserManagement.Application.Users.Responses;
using UserManagement.Tests.Endpoints.Common;

namespace UserManagement.Tests.Endpoints.Users;

public class UsersEndpointsTests(UserManagementApiFactory factory) : EndpointTestBase(factory)
{
    private readonly UserResponse neo = new()
    {
        Id = Guid.NewGuid(),
        UserName = "neo",
        Email = "neo@example.com",
        EmailConfirmed = true
    };

    [Fact]
    public async Task Should_ReturnUser_When_GettingByNameFromQuery()
    {
        Sender.Send(new GetUserQuery { UserName = "neo" }, Arg.Any<CancellationToken>()).Returns(neo);

        var response = await Service.GetAsync("api/users?userName=neo");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await ReadJson(response);
        json.GetProperty("id").GetGuid().Should().Be(neo.Id);
        json.GetProperty("userName").GetString().Should().Be("neo");
        json.GetProperty("emailConfirmed").GetBoolean().Should().BeTrue();
    }

    [Fact]
    public async Task Should_PassNullUserName_When_QueryParameterIsMissing()
    {
        await Service.GetAsync("api/users");

        await Sender.Received(1).Send(new GetUserQuery(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_ReturnCurrentUser_When_GettingMe()
    {
        Sender.Send(new GetUserByIdQuery { Id = CurrentUserId }, Arg.Any<CancellationToken>()).Returns(neo);

        var response = await Player.GetAsync("api/users/me");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await ReadJson(response)).GetProperty("userName").GetString().Should().Be("neo");
    }

    [Fact]
    public async Task Should_DeleteCurrentUser_When_DeletingMe()
    {
        Sender.Send(new RemoveUserCommand { Id = CurrentUserId }, Arg.Any<CancellationToken>())
            .Returns(IdentityResult.Success);

        var response = await Player.DeleteAsync("api/users/me");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await ReadJson(response)).GetProperty("succeeded").GetBoolean().Should().BeTrue();
    }

    [Fact]
    public async Task Should_ReturnPagedResponse_When_GettingUsersPage()
    {
        Sender.Send(new GetUsersListQuery { PageNumber = 2, PageSize = 5 }, Arg.Any<CancellationToken>())
            .Returns(new GetPagedResponse<UserResponse>
            {
                PageNumber = 2,
                PageSize = 5,
                TotalResults = 6,
                TotalPages = 2,
                Results = [neo]
            });

        var response = await Service.GetAsync("api/users/all?pageNumber=2&pageSize=5");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await ReadJson(response);
        json.GetProperty("results")[0].GetProperty("userName").GetString().Should().Be("neo");
        json.GetProperty("pageNumber").GetInt32().Should().Be(2);
        json.GetProperty("pageSize").GetInt32().Should().Be(5);
        json.GetProperty("totalResults").GetInt64().Should().Be(6);
        json.GetProperty("totalPages").GetInt64().Should().Be(2);
    }

    [Theory]
    [InlineData("api/users/all")]
    [InlineData("api/users/all?pageNumber=1")]
    [InlineData("api/users/all?pageSize=5")]
    public async Task Should_ReturnBadRequest_When_PagingParameterIsMissing(string url)
    {
        var response = await Service.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        Sender.ReceivedCalls().Should().BeEmpty();
    }

    [Fact]
    public async Task Should_SendCreateCommandFromBody_When_CreatingUser()
    {
        var command = new CreateUserCommand
        {
            UserName = "neo",
            Email = "neo@example.com",
            Password = "P@ssw0rd!",
            NickName = "Neo"
        };
        Sender.Send(command, Arg.Any<CancellationToken>()).Returns(IdentityResult.Success);

        var response = await Service.PostAsync("api/users", Json(command));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await ReadJson(response)).GetProperty("succeeded").GetBoolean().Should().BeTrue();
    }

    // Identity failures are part of the 200 response body, not an error status.
    [Fact]
    public async Task Should_ReturnOkWithErrors_When_IdentityOperationFails()
    {
        Sender.Send(Arg.Any<CreateUserCommand>(), Arg.Any<CancellationToken>())
            .Returns(IdentityResult.Failed(new IdentityError { Code = "DuplicateUserName", Description = "taken" }));

        var response = await Service.PostAsync("api/users", Json(new { userName = "neo", password = "x" }));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await ReadJson(response);
        json.GetProperty("succeeded").GetBoolean().Should().BeFalse();
        json.GetProperty("errors")[0].GetProperty("code").GetString().Should().Be("DuplicateUserName");
    }

    [Fact]
    public async Task Should_SendUpdateCommandFromBody_When_UpdatingUser()
    {
        await Service.PutAsync("api/users", Json(new { userName = "neo", email = "new@example.com" }));

        await Sender.Received(1).Send(
            new UpdateUserCommand { UserName = "neo", Email = "new@example.com" },
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_BindIdFromRoute_When_DeletingUser()
    {
        Sender.Send(new RemoveUserCommand { Id = neo.Id }, Arg.Any<CancellationToken>())
            .Returns(IdentityResult.Success);

        var response = await Service.DeleteAsync($"api/users/{neo.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await ReadJson(response)).GetProperty("succeeded").GetBoolean().Should().BeTrue();
    }

    [Fact]
    public async Task Should_ReturnNotFound_When_DeletedUserDoesNotExist()
    {
        var id = Guid.NewGuid();
        Sender.Send(new RemoveUserCommand { Id = id }, Arg.Any<CancellationToken>())
            .Returns(Task.FromException<IdentityResult>(new NotFoundException("User", id)));

        var response = await Service.DeleteAsync($"api/users/{id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData("api/users", """{ "userName": "ghost", "email": "ghost@example.com" }""")]
    [InlineData("api/users/changePassword", """{ "userName": "ghost", "currentPassword": "old", "newPassword": "new" }""")]
    [InlineData("api/users/roles", """{ "userName": "ghost", "rolesToAdd": ["Admin"] }""")]
    public async Task Should_ReturnNotFoundProblem_When_UpdatedUserDoesNotExist(string url, string body)
    {
        Sender.Send(Arg.Any<IRequest<IdentityResult>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<IdentityResult>(new NotFoundException("User", "ghost")));

        var response = await Service.PutAsync(url, RawJson(body));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
        var problem = await ReadJson(response);
        problem.GetProperty("status").GetInt32().Should().Be(404);
        problem.GetProperty("detail").GetString().Should().Be("Entity User (ghost) not found");
    }

    [Fact]
    public async Task Should_ReturnNotFoundWithoutSending_When_DeletedUserIdIsNotGuid()
    {
        var response = await Service.DeleteAsync("api/users/neo");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        Sender.ReceivedCalls().Should().BeEmpty();
    }

    [Fact]
    public async Task Should_SendPasswordCommandFromBody_When_ChangingPassword()
    {
        await Service.PutAsync(
            "api/users/changePassword",
            Json(new { userName = "neo", currentPassword = "old", newPassword = "new" }));

        await Sender.Received(1).Send(
            new UpdatePasswordCommand { UserName = "neo", CurrentPassword = "old", NewPassword = "new" },
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_SendBothRoleListsFromBody_When_UpdatingUserRoles()
    {
        await Service.PutAsync(
            "api/users/roles",
            Json(new { userName = "neo", rolesToAdd = new[] { "Admin", "Player" }, rolesToRemove = new[] { "Guest" } }));

        await Sender.Received(1).Send(
            Arg.Is<UpdateUserRolesCommand>(c =>
                c.UserName == "neo"
                && c.RolesToAdd!.SequenceEqual(new[] { "Admin", "Player" })
                && c.RolesToRemove!.SequenceEqual(new[] { "Guest" })),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_LeaveMissingListNull_When_UpdatingUserRoles()
    {
        await Service.PutAsync("api/users/roles", Json(new { userName = "neo", rolesToRemove = new[] { "Admin" } }));

        // Arg.Is takes an expression tree, where `is null` is not allowed.
        await Sender.Received(1).Send(
            Arg.Is<UpdateUserRolesCommand>(c => c.RolesToAdd == null && c.RolesToRemove!.Single() == "Admin"),
            Arg.Any<CancellationToken>());
    }
}
