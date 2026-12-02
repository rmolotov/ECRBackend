using System.Net;

using static Shared.Api.Constants.Authentication;

namespace UserManagement.Tests.Endpoints.Common;

public class AuthorizationTests(UserManagementApiFactory factory) : EndpointTestBase(factory)
{
    private const string Id = "0f8fad5b-d9cb-469f-a165-70867728950e";

    public static TheoryData<string, string, string> Routes => new()
    {
        { "GET", "api/users?userName=neo", AuthorizationPolicies.ApiScope },
        { "GET", "api/users/me", AuthorizationPolicies.UserScope },
        { "DELETE", "api/users/me", AuthorizationPolicies.UserScope },
        { "GET", "api/users/all?pageNumber=1&pageSize=5", AuthorizationPolicies.ApiScope },
        { "POST", "api/users", AuthorizationPolicies.ApiScope },
        { "PUT", "api/users", AuthorizationPolicies.ApiScope },
        { "DELETE", $"api/users/{Id}", AuthorizationPolicies.ApiScope },
        { "PUT", "api/users/changePassword", AuthorizationPolicies.ApiScope },
        { "PUT", "api/users/roles", AuthorizationPolicies.ApiScope },
        { "GET", "api/users/me/profile", AuthorizationPolicies.UserScope },
        { "PUT", "api/users/me/profile", AuthorizationPolicies.UserScope },
        { "GET", $"api/users/{Id}/profile", AuthorizationPolicies.UserScope },
        { "GET", "api/users/profile?nickName=Neo", AuthorizationPolicies.UserScope },
        { "GET", "api/roles?roleName=Admin", AuthorizationPolicies.ApiScope },
        { "GET", "api/roles/all?pageNumber=1&pageSize=5", AuthorizationPolicies.ApiScope },
        { "POST", "api/roles", AuthorizationPolicies.ApiScope },
        { "PUT", "api/roles", AuthorizationPolicies.ApiScope },
        { "DELETE", "api/roles?roleName=Admin", AuthorizationPolicies.ApiScope }
    };

    public static TheoryData<string, string> RouteUrls
    {
        get
        {
            var data = new TheoryData<string, string>();
            foreach (var row in Routes)
                data.Add((string)row[0], (string)row[1]);
            return data;
        }
    }

    private static string OtherScope(string scope) =>
        scope == AuthorizationPolicies.ApiScope ? AuthorizationPolicies.UserScope : AuthorizationPolicies.ApiScope;

    private async Task<HttpResponseMessage> Send(HttpClient client, string method, string url) =>
        await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), url));

    private void SenderShouldNotBeCalled() => Sender.ReceivedCalls().Should().BeEmpty();

    [Theory]
    [MemberData(nameof(RouteUrls))]
    public async Task Should_ReturnUnauthorized_When_TokenIsMissing(string method, string url)
    {
        var response = await Send(Anonymous, method, url);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        SenderShouldNotBeCalled();
    }

    [Theory]
    [MemberData(nameof(Routes))]
    public async Task Should_ReturnForbidden_When_TokenLacksRequiredScope(string method, string url, string scope)
    {
        var client = Factory.CreateClient(TestTokens.Create(CurrentUserId, [OtherScope(scope), "openid"]));

        var response = await Send(client, method, url);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        SenderShouldNotBeCalled();
    }

    [Fact]
    public async Task Should_ReturnForbidden_When_TokenHasNoScopes()
    {
        var client = Factory.CreateClient(TestTokens.Create(CurrentUserId, []));

        var response = await client.GetAsync("api/users/me");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Should_ReturnUnauthorized_When_TokenIsExpired()
    {
        var client = Factory.CreateClient(TestTokens.Create(
            CurrentUserId,
            [AuthorizationPolicies.UserScope],
            expires: DateTime.UtcNow.AddMinutes(-1)));

        var response = await client.GetAsync("api/users/me");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Should_ReturnUnauthorized_When_TokenSignatureIsForeign()
    {
        var client = Factory.CreateClient(TestTokens.Create(
            CurrentUserId,
            [AuthorizationPolicies.UserScope],
            foreignSignature: true));

        var response = await client.GetAsync("api/users/me");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Should_ReturnUnauthorized_When_SchemeIsNotBearer()
    {
        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Basic", "bmVvOnBhc3M=");

        var response = await client.GetAsync("api/users/me");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Should_Authorize_When_TokenHasRequiredScopeAmongOthers()
    {
        var client = Factory.CreateClient(TestTokens.Create(
            CurrentUserId,
            ["openid", AuthorizationPolicies.UserScope, "profile"]));

        var response = await client.GetAsync("api/users/me");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Should_AllowAnonymous_When_HealthCheckIsRequested()
    {
        var response = await Anonymous.GetAsync("diagnostic/healthcheck");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
