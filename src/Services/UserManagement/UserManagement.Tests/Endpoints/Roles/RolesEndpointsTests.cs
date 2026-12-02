using System.Net;
using Microsoft.AspNetCore.Identity;
using Shared.Application.Models.Common.Responses;
using UserManagement.Application.Roles.Commands.CreateRole;
using UserManagement.Application.Roles.Commands.RemoveRole;
using UserManagement.Application.Roles.Commands.UpdateRole;
using UserManagement.Application.Roles.Queries;
using UserManagement.Tests.Endpoints.Common;

namespace UserManagement.Tests.Endpoints.Roles;

public class RolesEndpointsTests(UserManagementApiFactory factory) : EndpointTestBase(factory)
{
    [Fact]
    public async Task Should_ReturnRole_When_GettingByNameFromQuery()
    {
        var admin = new IdentityRole<Guid>("Admin") { Id = Guid.NewGuid() };
        Sender.Send(new GetRoleQuery { RoleName = "Admin" }, Arg.Any<CancellationToken>()).Returns(admin);

        var response = await Service.GetAsync("api/roles?roleName=Admin");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await ReadJson(response);
        json.GetProperty("id").GetGuid().Should().Be(admin.Id);
        json.GetProperty("name").GetString().Should().Be("Admin");
    }

    [Fact]
    public async Task Should_ReturnPagedResponse_When_GettingRolesPage()
    {
        var admin = new IdentityRole<Guid>("Admin") { Id = Guid.NewGuid() };
        Sender.Send(new GetRolesListQuery { PageNumber = 3, PageSize = 50 }, Arg.Any<CancellationToken>())
            .Returns(new GetPagedResponse<IdentityRole<Guid>>
            {
                PageNumber = 3,
                PageSize = 50,
                TotalResults = 101,
                TotalPages = 3,
                Results = [admin]
            });

        var response = await Service.GetAsync("api/roles/all?pageNumber=3&pageSize=50");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await ReadJson(response);
        json.GetProperty("results")[0].GetProperty("name").GetString().Should().Be("Admin");
        json.GetProperty("pageNumber").GetInt32().Should().Be(3);
        json.GetProperty("pageSize").GetInt32().Should().Be(50);
        json.GetProperty("totalResults").GetInt64().Should().Be(101);
        json.GetProperty("totalPages").GetInt64().Should().Be(3);
    }

    [Theory]
    [InlineData("api/roles/all")]
    [InlineData("api/roles/all?pageNumber=1")]
    [InlineData("api/roles/all?pageSize=5")]
    public async Task Should_ReturnBadRequest_When_PagingParameterIsMissing(string url)
    {
        var response = await Service.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        Sender.ReceivedCalls().Should().BeEmpty();
    }

    [Fact]
    public async Task Should_CreateRoleFromJsonString_When_PostingRole()
    {
        Sender.Send(new CreateRoleCommand { RoleName = "Admin" }, Arg.Any<CancellationToken>()).Returns(IdentityResult.Success);

        var response = await Service.PostAsync("api/roles", RawJson("\"Admin\""));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await ReadJson(response)).GetProperty("succeeded").GetBoolean().Should().BeTrue();
    }

    [Fact]
    public async Task Should_SendRenameFromBody_When_PuttingRole()
    {
        await Service.PutAsync("api/roles", Json(new { currentRoleName = "Admin", newRoleName = "Moderator" }));

        await Sender.Received(1).Send(
            Arg.Is<UpdateRoleCommand>(c => c.CurrentRoleName == "Admin" && c.NewRoleName == "Moderator"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_BindRoleNameFromQuery_When_DeletingRole()
    {
        await Service.DeleteAsync("api/roles?roleName=Admin");

        await Sender.Received(1).Send(new RemoveRoleCommand { RoleName = "Admin" }, Arg.Any<CancellationToken>());
    }
}
