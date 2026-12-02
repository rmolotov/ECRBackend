using Shared.Application.Exceptions;
using UserManagement.Application.Profiles.Queries;
using UserManagement.Persistence.Database;
using UserManagement.Tests.Common;

namespace UserManagement.Tests.Commands.Profiles;

public class ProfileQueryHandlersTests : IDisposable
{
    private readonly SqliteDatabase database = new();
    private readonly UserManagementContext context;

    public ProfileQueryHandlersTests()
    {
        context = database.CreateContext();
    }

    public void Dispose()
    {
        context.Dispose();
        database.Dispose();
    }

    [Fact]
    public async Task Should_ReturnProfile_When_IdExists()
    {
        var profile = await context.AddPlayer("Neo", "https://cdn.example.com/neo.png");

        var response = await new GetPlayerProfileQueryHandler(context)
            .Handle(new GetPlayerProfileQuery { Id = profile.Id }, CancellationToken.None);

        response.Should().BeEquivalentTo(new
        {
            profile.Id,
            NickName = "Neo",
            AvatarUrl = "https://cdn.example.com/neo.png",
            CreatedAt = TestData.UtcNow
        });
    }

    [Fact]
    public async Task Should_ThrowNotFound_When_IdDoesNotExist()
    {
        var act = () => new GetPlayerProfileQueryHandler(context)
            .Handle(new GetPlayerProfileQuery { Id = Guid.NewGuid() }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*PlayerProfile*");
    }

    [Theory]
    [InlineData("Neo")]
    [InlineData("neo")]
    [InlineData("NEO")]
    public async Task Should_ReturnProfile_When_NickNameMatchesIgnoringCase(string nickName)
    {
        var profile = await context.AddPlayer("Neo");

        var response = await new GetPlayerProfileByNickNameQueryHandler(context)
            .Handle(new GetPlayerProfileByNickNameQuery { NickName = nickName }, CancellationToken.None);

        response.Id.Should().Be(profile.Id);
        response.NickName.Should().Be("Neo");
    }

    [Fact]
    public async Task Should_ThrowNotFound_When_NickNameDoesNotExist()
    {
        await context.AddPlayer("Neo");

        var act = () => new GetPlayerProfileByNickNameQueryHandler(context)
            .Handle(new GetPlayerProfileByNickNameQuery { NickName = "Smith" }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*Smith*");
    }
}
