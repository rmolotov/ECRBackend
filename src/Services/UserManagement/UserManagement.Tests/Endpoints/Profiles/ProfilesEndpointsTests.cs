using System.Net;
using UserManagement.Application.Profiles.Commands.UpdatePlayerProfile;
using UserManagement.Application.Profiles.Queries;
using UserManagement.Application.Profiles.Responses;
using UserManagement.Tests.Endpoints.Common;

namespace UserManagement.Tests.Endpoints.Profiles;

public class ProfilesEndpointsTests(UserManagementApiFactory factory) : EndpointTestBase(factory)
{
    private static PlayerProfileResponse Profile(Guid id) => new()
    {
        Id = id,
        NickName = "Neo",
        AvatarUrl = "https://cdn.example.com/neo.png",
        CreatedAt = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc)
    };

    [Fact]
    public async Task Should_ReturnCurrentPlayerProfile_When_GettingMyProfile()
    {
        Sender.Send(Arg.Is<GetPlayerProfileQuery>(q => q.Id == CurrentUserId), Arg.Any<CancellationToken>())
            .Returns(Profile(CurrentUserId));

        var response = await Player.GetAsync("api/users/me/profile");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await ReadJson(response);
        json.GetProperty("id").GetGuid().Should().Be(CurrentUserId);
        json.GetProperty("nickName").GetString().Should().Be("Neo");
        json.GetProperty("avatarUrl").GetString().Should().Be("https://cdn.example.com/neo.png");
        json.GetProperty("createdAt").GetDateTime().Should().Be(new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc));
    }

    [Fact]
    public async Task Should_TakeUserIdFromToken_When_UpdatingMyProfile()
    {
        var response = await Player.PutAsync(
            "api/users/me/profile",
            Json(new { userId = Guid.NewGuid(), nickName = "TheOne", avatarUrl = "" }));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        await Sender.Received(1).Send(
            Arg.Is<UpdatePlayerProfileCommand>(c =>
                c.UserId == CurrentUserId && c.NickName == "TheOne" && c.AvatarUrl == ""),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_KeepOmittedFieldsNull_When_UpdatingMyProfilePartially()
    {
        await Player.PutAsync("api/users/me/profile", Json(new { nickName = "TheOne" }));

        await Sender.Received(1).Send(
            Arg.Is<UpdatePlayerProfileCommand>(c => c.NickName == "TheOne" && c.AvatarUrl == null),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_ReturnProfileFromRoute_When_GettingProfileById()
    {
        var id = Guid.NewGuid();
        Sender.Send(Arg.Is<GetPlayerProfileQuery>(q => q.Id == id), Arg.Any<CancellationToken>())
            .Returns(Profile(id));

        var response = await Player.GetAsync($"api/users/{id}/profile");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await ReadJson(response)).GetProperty("id").GetGuid().Should().Be(id);
    }

    [Fact]
    public async Task Should_BindNickNameFromQuery_When_GettingProfileByNickName()
    {
        Sender.Send(new GetPlayerProfileByNickNameQuery { NickName = "Neo" }, Arg.Any<CancellationToken>())
            .Returns(Profile(Guid.NewGuid()));

        var response = await Player.GetAsync("api/users/profile?nickName=Neo");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await ReadJson(response)).GetProperty("nickName").GetString().Should().Be("Neo");
    }
}
