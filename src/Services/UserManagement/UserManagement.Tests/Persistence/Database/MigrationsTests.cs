using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using UserManagement.Persistence.Database;
using UserManagement.Persistence.Database.Migrations;

namespace UserManagement.Tests.Persistence.Database;

// Npgsql model only: the connection string is never opened, so no PostgreSQL is needed.
public class MigrationsTests : IDisposable
{
    private const string NpgsqlProvider = "Npgsql.EntityFrameworkCore.PostgreSQL";

    private readonly UserManagementContext context = new(
        new DbContextOptionsBuilder<UserManagementContext>()
            .UseNpgsql("Host=unused;Database=unused")
            .Options);

    public void Dispose() => context.Dispose();

    private static IReadOnlyList<MigrationOperation> UpOperations(Migration migration)
    {
        migration.ActiveProvider = NpgsqlProvider;
        return migration.UpOperations;
    }

    [Fact]
    public void Should_HaveNoPendingModelChanges_When_ComparedWithLastSnapshot()
    {
        var migrationsAssembly = context.GetService<IMigrationsAssembly>();
        var snapshot = migrationsAssembly.ModelSnapshot!.Model;
        var initializedSnapshot = context.GetService<IModelRuntimeInitializer>().Initialize(snapshot);
        var currentModel = context.GetService<IDesignTimeModel>().Model;

        var hasDifferences = context.GetService<IMigrationsModelDiffer>().HasDifferences(
            initializedSnapshot.GetRelationalModel(),
            currentModel.GetRelationalModel());

        hasDifferences.Should().BeFalse("run `dotnet ef migrations add` after changing the model");
    }

    [Fact]
    public void Should_CreateProfilesTableCascadingFromAccounts_When_AddPlayerProfilesIsApplied()
    {
        var table = UpOperations(new AddPlayerProfiles()).OfType<CreateTableOperation>()
            .Should().ContainSingle(t => t.Name == "PlayerProfiles").Subject;

        table.Columns.Select(c => c.Name).Should().BeEquivalentTo(
            "Id", "NickName", "NormalizedNickName", "AvatarUrl", "CreatedAt");
        var foreignKey = table.ForeignKeys.Should().ContainSingle().Subject;
        foreignKey.PrincipalTable.Should().Be("AspNetUsers");
        foreignKey.OnDelete.Should().Be(ReferentialAction.Cascade);
    }

    [Fact]
    public void Should_MoveNickNamesIntoProfiles_When_AddPlayerProfilesIsApplied()
    {
        var operations = UpOperations(new AddPlayerProfiles());

        operations.OfType<SqlOperation>().Should().Contain(o =>
            o.Sql.Contains("INSERT INTO \"PlayerProfiles\"") && o.Sql.Contains("LOWER("));
        operations.OfType<DropColumnOperation>()
            .Where(o => o.Table == "AspNetUsers")
            .Select(o => o.Name)
            .Should().BeEquivalentTo("Level", "NickName");
    }

    [Fact]
    public void Should_CreateUniqueNormalizedNickNameIndex_When_AddPlayerProfilesIsApplied()
    {
        var index = UpOperations(new AddPlayerProfiles()).OfType<CreateIndexOperation>()
            .Should().ContainSingle(i => i.Table == "PlayerProfiles").Subject;

        index.Columns.Should().Equal("NormalizedNickName");
        index.IsUnique.Should().BeTrue();
    }

    [Fact]
    public void Should_ListMigrationsInOrder_When_AssemblyIsScanned()
    {
        context.Database.GetMigrations().Should().Equal(
            "20261115182304_Initial",
            "20261128114143_AddPlayerProfiles");
    }
}
