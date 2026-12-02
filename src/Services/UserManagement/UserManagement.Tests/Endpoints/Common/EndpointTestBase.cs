using System.Net.Http.Json;
using System.Text.Json;
using MediatR;
using NSubstitute.ClearExtensions;

namespace UserManagement.Tests.Endpoints.Common;

public abstract class EndpointTestBase : IClassFixture<UserManagementApiFactory>
{
    protected EndpointTestBase(UserManagementApiFactory factory)
    {
        Factory = factory;
        Sender = factory.Sender;
        // The fixture (and its ISender substitute) is shared by all tests of a class.
        Sender.ClearSubstitute(ClearOptions.All);

        CurrentUserId = Guid.NewGuid();
        Player = factory.CreateClient(TestTokens.Player(CurrentUserId));
        Service = factory.CreateClient(TestTokens.Service());
        Anonymous = factory.CreateClient(token: null);
    }

    protected UserManagementApiFactory Factory { get; }
    protected ISender Sender { get; }
    protected Guid CurrentUserId { get; }

    protected HttpClient Player { get; }
    protected HttpClient Service { get; }
    protected HttpClient Anonymous { get; }

    protected static async Task<JsonElement> ReadJson(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<JsonElement>();

    protected static HttpContent Json(object body) => JsonContent.Create(body);

    protected static HttpContent RawJson(string json) =>
        new StringContent(json, System.Text.Encoding.UTF8, "application/json");
}
