using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using UserManagement.Tests.Common;

namespace UserManagement.Tests.Persistence.Database;

public class PlayerProfileConfigurationTests : IDisposable
{
    private readonly SqliteDatabase database = new();

    public void Dispose() => database.Dispose();

    [Fact]
    public async Task Should_RoundTripAllFields_When_ProfileIsSaved()
    {
        Guid id;
        await using (var context = database.CreateContext())
        {
            id = (await context.AddPlayer("Neo", "https://cdn.example.com/neo.png")).Id;
        }

        await using (var context = database.CreateContext())
        {
            var loaded = await context.PlayerProfiles.SingleAsync(p => p.Id == id);

            loaded.NickName.Should().Be("Neo");
            loaded.NormalizedNickName.Should().Be("neo");
            loaded.AvatarUrl.Should().Be("https://cdn.example.com/neo.png");
            loaded.CreatedAt.Should().Be(TestData.UtcNow);
        }
    }

    [Fact]
    public async Task Should_RejectProfile_When_NickNameDiffersOnlyByCase()
    {
        await using var context = database.CreateContext();
        await context.AddPlayer("Neo");

        var act = () => context.AddPlayer("NEO");

        await act.Should().ThrowAsync<DbUpdateException>()
            .Where(e => e.InnerException is SqliteException);
    }

    [Fact]
    public async Task Should_RejectProfile_When_AccountDoesNotExist()
    {
        await using var context = database.CreateContext();
        context.PlayerProfiles.Add(TestData.Profile(Guid.NewGuid(), "Orphan"));

        var act = () => context.SaveChangesAsync();

        await act.Should().ThrowAsync<DbUpdateException>()
            .Where(e => e.InnerException!.Message.Contains("FOREIGN KEY"));
    }

    [Fact]
    public async Task Should_DeleteProfile_When_AccountIsDeleted()
    {
        Guid id;
        await using (var context = database.CreateContext())
            id = (await context.AddPlayer("Neo")).Id;

        // A fresh context does not track the profile, so only the database cascade can remove it.
        await using (var context = database.CreateContext())
        {
            context.Users.Remove(await context.Users.SingleAsync(u => u.Id == id));
            await context.SaveChangesAsync();
        }

        await using (var context = database.CreateContext())
            (await context.PlayerProfiles.AnyAsync(p => p.Id == id)).Should().BeFalse();
    }
}
