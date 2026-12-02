using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using UserManagement.Application.Interfaces;
using UserManagement.Core.Entities.Profiles;
using UserManagement.Persistence.Database;
using UserManagement.Tests.Common;

using static Shared.Api.Constants.Authentication;

namespace UserManagement.Tests.Endpoints.Common;

// Real MediatR pipeline, validators and handlers behind the HTTP layer; only the database is SQLite.
// The database is shared by the tests of this class, so each test creates its own players.
public class RealPipelineEndpointsTests(RealPipelineApiFactory factory) : IClassFixture<RealPipelineApiFactory>
{
    private HttpClient PlayerClient(Guid userId) => factory.CreateClient(TestTokens.Player(userId));

    private async Task<PlayerProfile> AddPlayer(string nickName)
    {
        using var scope = factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<UserManagementContext>().AddPlayer(nickName);
    }

    private async Task AddRole(string name)
    {
        using var scope = factory.Services.CreateScope();
        var result = await scope.ServiceProvider.GetRequiredService<IRoleRepository>().Create(name);
        result.Succeeded.Should().BeTrue();
    }

    private static async Task<JsonElement> Errors(HttpResponseMessage response)
    {
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors");
    }

    [Fact]
    public async Task Should_ReturnValidationProblem_When_PagingIsOutOfRange()
    {
        var client = factory.CreateClient(TestTokens.Service());

        var errors = await Errors(await client.GetAsync("api/users/all?pageNumber=0&pageSize=1001"));

        errors.TryGetProperty("PageNumber", out _).Should().BeTrue();
        errors.TryGetProperty("PageSize", out _).Should().BeTrue();
    }

    [Fact]
    public async Task Should_ReturnValidationProblem_When_NickNameIsInvalid()
    {
        var neo = await AddPlayer("NeoInvalid");

        var response = await PlayerClient(neo.Id).PutAsJsonAsync("api/users/me/profile", new { nickName = "a b" });

        (await Errors(response)).TryGetProperty("NickName", out _).Should().BeTrue();
    }

    [Fact]
    public async Task Should_ReturnValidationProblem_When_TokenHasNoSubject()
    {
        var client = factory.CreateClient(TestTokens.Create(null, [AuthorizationPolicies.UserScope]));

        var errors = await Errors(await client.GetAsync("api/users/me/profile"));

        errors.TryGetProperty("Id", out _).Should().BeTrue();
    }

    [Fact]
    public async Task Should_ReturnNotFound_When_ProfileDoesNotExist()
    {
        var response = await PlayerClient(Guid.NewGuid()).GetAsync("api/users/me/profile");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Should_ReturnValidationProblem_When_UpdatedUserRoleDoesNotExist()
    {
        await AddRole("RealPipelineAdmin");
        var service = factory.CreateClient(TestTokens.Service());

        var response = await service.PutAsJsonAsync(
            "api/users/roles",
            new { userName = "neo", rolesToAdd = new[] { "realpipelineadmin", "RealPipelineGhost" } });

        (await Errors(response)).GetProperty("RolesToAdd")[0].GetString()
            .Should().Be("Roles RealPipelineGhost do not exist");
    }

    [Fact]
    public async Task Should_ReturnNotFound_When_UpdatedRolesUserDoesNotExist()
    {
        await AddRole("RealPipelinePlayer");
        var service = factory.CreateClient(TestTokens.Service());

        var response = await service.PutAsJsonAsync(
            "api/users/roles",
            new { userName = "real-pipeline-ghost", rolesToAdd = new[] { "RealPipelinePlayer" } });

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Should_ReturnBadRequest_When_AvatarIsNotHttpUrl()
    {
        var neo = await AddPlayer("NeoAvatar");

        var response = await PlayerClient(neo.Id)
            .PutAsJsonAsync("api/users/me/profile", new { avatarUrl = "ftp://cdn.example.com/a.png" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Should_ReturnConflict_When_NickNameIsTakenByAnotherPlayer()
    {
        await AddPlayer("Trinity1");
        var neo = await AddPlayer("NeoTaken");

        var response = await PlayerClient(neo.Id).PutAsJsonAsync("api/users/me/profile", new { nickName = "TRINITY1" });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Should_CreateAccountWithProfile_When_ServiceCreatesUser()
    {
        var service = factory.CreateClient(TestTokens.Service());

        var created = await service.PostAsJsonAsync(
            "api/users",
            new { userName = "neo-created", password = "P@ssw0rd!", nickName = "NeoCreated" });

        created.StatusCode.Should().Be(HttpStatusCode.OK);
        var user = await service.GetFromJsonAsync<JsonElement>("api/users?userName=neo-created");
        var profile = await PlayerClient(Guid.NewGuid())
            .GetFromJsonAsync<JsonElement>("api/users/profile?nickName=neocreated");
        profile.GetProperty("id").GetGuid().Should().Be(user.GetProperty("id").GetGuid());
        profile.GetProperty("nickName").GetString().Should().Be("NeoCreated");
    }

    [Fact]
    public async Task Should_ReturnConflictWithoutAccount_When_CreatedUserNickNameIsTaken()
    {
        await AddPlayer("TrinityHere");
        var service = factory.CreateClient(TestTokens.Service());

        var response = await service.PostAsJsonAsync(
            "api/users",
            new { userName = "trinity-copy", password = "P@ssw0rd!", nickName = "TRINITYHERE" });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await service.GetAsync("api/users?userName=trinity-copy")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
