using Microsoft.EntityFrameworkCore;
using Shared.Application.Exceptions;
using UserManagement.Application.Profiles.Commands.CreatePlayerProfile;
using UserManagement.Application.Profiles.Commands.UpdatePlayerProfile;
using UserManagement.Core.Entities.Profiles;
using UserManagement.Persistence.Database;
using UserManagement.Tests.Common;

namespace UserManagement.Tests.Commands.Profiles;

public class ProfileCommandHandlersTests : IDisposable
{
    private readonly SqliteDatabase database = new();
    private readonly UserManagementContext context;

    public ProfileCommandHandlersTests()
    {
        context = database.CreateContext();
    }

    public void Dispose()
    {
        context.Dispose();
        database.Dispose();
    }

    private async Task<PlayerProfile> Reload(Guid id)
    {
        await using var fresh = database.CreateContext();
        return await fresh.PlayerProfiles.SingleAsync(p => p.Id == id);
    }

    private async Task<Guid> AddAccount()
    {
        var user = TestData.User("neo");
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return user.Id;
    }

    [Fact]
    public async Task Should_CreateProfileWithNormalizedNickName_When_AccountHasNoProfile()
    {
        var userId = await AddAccount();

        await new CreatePlayerProfileCommandHandler(context).Handle(
            new CreatePlayerProfileCommand { UserId = userId, NickName = "Neo" },
            CancellationToken.None);

        var profile = await Reload(userId);
        profile.NickName.Should().Be("Neo");
        profile.NormalizedNickName.Should().Be("neo");
        profile.AvatarUrl.Should().BeNull();
        profile.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task Should_ThrowConflict_When_ProfileAlreadyExists()
    {
        var existing = await context.AddPlayer("Neo");

        var act = () => new CreatePlayerProfileCommandHandler(context).Handle(
            new CreatePlayerProfileCommand { UserId = existing.Id, NickName = "Other" },
            CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>().WithMessage("*already exists*");
    }

    [Fact]
    public async Task Should_ThrowConflict_When_NickNameIsTakenInAnotherCase()
    {
        await context.AddPlayer("Neo");
        var userId = await AddAccount();

        var act = () => new CreatePlayerProfileCommandHandler(context).Handle(
            new CreatePlayerProfileCommand { UserId = userId, NickName = "nEO" },
            CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>().WithMessage("*nEO*taken*");
    }

    [Fact]
    public async Task Should_ThrowNotFound_When_UpdatedProfileDoesNotExist()
    {
        var act = () => new UpdatePlayerProfileCommandHandler(context).Handle(
            new UpdatePlayerProfileCommand { UserId = Guid.NewGuid(), NickName = "Neo" },
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Should_ChangeNickNameAndAvatar_When_BothAreSet()
    {
        var profile = await context.AddPlayer("Neo");

        await new UpdatePlayerProfileCommandHandler(context).Handle(
            new UpdatePlayerProfileCommand
            {
                UserId = profile.Id,
                NickName = "TheOne",
                AvatarUrl = "https://cdn.example.com/one.png"
            },
            CancellationToken.None);

        var saved = await Reload(profile.Id);
        saved.NickName.Should().Be("TheOne");
        saved.NormalizedNickName.Should().Be("theone");
        saved.AvatarUrl.Should().Be("https://cdn.example.com/one.png");
    }

    [Fact]
    public async Task Should_AllowCaseOnlyChange_When_NickNameBelongsToSamePlayer()
    {
        var profile = await context.AddPlayer("Neo");

        await new UpdatePlayerProfileCommandHandler(context).Handle(
            new UpdatePlayerProfileCommand { UserId = profile.Id, NickName = "NEO" },
            CancellationToken.None);

        var saved = await Reload(profile.Id);
        saved.NickName.Should().Be("NEO");
        saved.NormalizedNickName.Should().Be("neo");
    }

    [Fact]
    public async Task Should_ThrowConflict_When_NickNameBelongsToAnotherPlayer()
    {
        await context.AddPlayer("Trinity");
        var profile = await context.AddPlayer("Neo");

        var act = () => new UpdatePlayerProfileCommandHandler(context).Handle(
            new UpdatePlayerProfileCommand { UserId = profile.Id, NickName = "trinity" },
            CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
        (await Reload(profile.Id)).NickName.Should().Be("Neo");
    }

    [Fact]
    public async Task Should_KeepFields_When_UpdateHasNoValues()
    {
        var profile = await context.AddPlayer("Neo", "https://cdn.example.com/neo.png");

        await new UpdatePlayerProfileCommandHandler(context).Handle(
            new UpdatePlayerProfileCommand { UserId = profile.Id },
            CancellationToken.None);

        var saved = await Reload(profile.Id);
        saved.NickName.Should().Be("Neo");
        saved.AvatarUrl.Should().Be("https://cdn.example.com/neo.png");
    }

    [Fact]
    public async Task Should_RemoveAvatar_When_AvatarIsEmptyString()
    {
        var profile = await context.AddPlayer("Neo", "https://cdn.example.com/neo.png");

        await new UpdatePlayerProfileCommandHandler(context).Handle(
            new UpdatePlayerProfileCommand { UserId = profile.Id, AvatarUrl = "" },
            CancellationToken.None);

        (await Reload(profile.Id)).AvatarUrl.Should().BeNull();
    }
}
