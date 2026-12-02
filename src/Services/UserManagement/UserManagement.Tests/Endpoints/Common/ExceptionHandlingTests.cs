using System.Net;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Shared.Application.Exceptions;
using UserManagement.Application.Profiles.Queries;
using UserManagement.Application.Profiles.Responses;

namespace UserManagement.Tests.Endpoints.Common;

public class ExceptionHandlingTests(UserManagementApiFactory factory) : EndpointTestBase(factory)
{
    private const string ProblemJson = "application/problem+json";

    private void GivenProfileQueryThrows(Exception exception) =>
        Sender.Send(Arg.Any<GetPlayerProfileQuery>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<PlayerProfileResponse>(exception));

    [Fact]
    public async Task Should_ReturnValidationProblem_When_ValidationFails()
    {
        GivenProfileQueryThrows(new ValidationException(
        [
            new ValidationFailure("Id", "'Id' must not be empty."),
            new ValidationFailure("Id", "second"),
            new ValidationFailure("NickName", "bad nickname")
        ]));

        var response = await Player.GetAsync("api/users/me/profile");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType!.MediaType.Should().Be(ProblemJson);
        var errors = (await ReadJson(response)).GetProperty("errors");
        errors.GetProperty("Id").EnumerateArray().Select(e => e.GetString())
            .Should().Equal("'Id' must not be empty.", "second");
        errors.GetProperty("NickName")[0].GetString().Should().Be("bad nickname");
    }

    [Fact]
    public async Task Should_ReturnNotFoundProblem_When_EntityIsMissing()
    {
        GivenProfileQueryThrows(new NotFoundException("PlayerProfile", CurrentUserId));

        var response = await Player.GetAsync("api/users/me/profile");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType!.MediaType.Should().Be(ProblemJson);
        var problem = await ReadJson(response);
        problem.GetProperty("status").GetInt32().Should().Be(404);
        problem.GetProperty("detail").GetString().Should().Contain(CurrentUserId.ToString());
    }

    [Fact]
    public async Task Should_ReturnConflictProblem_When_ConflictIsRaised()
    {
        GivenProfileQueryThrows(new ConflictException("Nickname Neo is already taken"));

        var response = await Player.GetAsync("api/users/me/profile");

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await ReadJson(response)).GetProperty("detail").GetString().Should().Be("Nickname Neo is already taken");
    }

    [Fact]
    public async Task Should_ReturnConflictProblem_When_PostgresUniqueIndexIsHit()
    {
        var unique = new PostgresException("duplicate key", "ERROR", "ERROR", PostgresErrorCodes.UniqueViolation);
        GivenProfileQueryThrows(new DbUpdateException("save failed", unique));

        var response = await Player.GetAsync("api/users/me/profile");

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Should_ReturnServerError_When_OtherDatabaseErrorOccurs()
    {
        var foreignKey = new PostgresException("fk", "ERROR", "ERROR", PostgresErrorCodes.ForeignKeyViolation);
        GivenProfileQueryThrows(new DbUpdateException("save failed", foreignKey));

        var response = await Player.GetAsync("api/users/me/profile");

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Should_ReturnServerError_When_ExceptionIsUnexpected()
    {
        GivenProfileQueryThrows(new InvalidOperationException("boom"));

        var response = await Player.GetAsync("api/users/me/profile");

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Should_ReturnBadRequestProblem_When_JsonBodyIsMalformed()
    {
        var response = await Player.PutAsync("api/users/me/profile", RawJson("{ \"nickName\": "));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType!.MediaType.Should().Be(ProblemJson);
        Sender.ReceivedCalls().Should().BeEmpty();
    }

    [Fact]
    public async Task Should_ReturnBadRequest_When_RequiredBodyIsMissing()
    {
        var response = await Player.PutAsync("api/users/me/profile", RawJson(""));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        Sender.ReceivedCalls().Should().BeEmpty();
    }

    [Theory]
    [InlineData("api/users/all?pageNumber=abc&pageSize=5")]
    [InlineData("api/users/all?pageNumber=1&pageSize=1.5")]
    public async Task Should_ReturnBadRequestProblem_When_QueryValueCannotBeParsed(string url)
    {
        var response = await Service.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType!.MediaType.Should().Be(ProblemJson);
        Sender.ReceivedCalls().Should().BeEmpty();
    }

    [Fact]
    public async Task Should_ReturnNotFound_When_RouteGuidIsMalformed()
    {
        var response = await Player.GetAsync("api/users/not-a-guid/profile");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        Sender.ReceivedCalls().Should().BeEmpty();
    }
}
