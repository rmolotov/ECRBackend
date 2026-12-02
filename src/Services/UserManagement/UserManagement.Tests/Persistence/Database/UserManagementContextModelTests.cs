using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using UserManagement.Application;
using UserManagement.Core.Entities.Profiles;
using UserManagement.Persistence.Database;
using UserManagement.Persistence.Models;
using UserManagement.Tests.Common;

namespace UserManagement.Tests.Persistence.Database;

public class UserManagementContextModelTests : IDisposable
{
    private readonly SqliteDatabase database = new();
    private readonly UserManagementContext context;

    public UserManagementContextModelTests()
    {
        context = database.CreateContext();
    }

    public void Dispose()
    {
        context.Dispose();
        database.Dispose();
    }

    // The design-time model keeps everything (e.g. check constraints) that the runtime model drops.
    private IModel Model => context.GetService<IDesignTimeModel>().Model;

    private IEntityType Entity<T>() => Model.FindEntityType(typeof(T))!;

    [Theory]
    [InlineData(typeof(ApplicationUser))]
    [InlineData(typeof(IdentityRole<Guid>))]
    [InlineData(typeof(PlayerProfile))]
    public void Should_UseGuidPrimaryKey_When_EntityIsMapped(Type entityType)
    {
        var key = Model.FindEntityType(entityType)!.FindPrimaryKey()!;

        key.Properties.Should().ContainSingle()
            .Which.ClrType.Should().Be<Guid>();
    }

    [Fact]
    public void Should_GenerateAccountIdOnClient_When_UserIsAdded()
    {
        Entity<ApplicationUser>().FindPrimaryKey()!.Properties[0].ValueGenerated
            .Should().Be(ValueGenerated.OnAdd);
    }

    [Fact]
    public void Should_NeverGenerateProfileId_When_ProfileIsAdded()
    {
        Entity<PlayerProfile>().FindProperty(nameof(PlayerProfile.Id))!.ValueGenerated
            .Should().Be(ValueGenerated.Never);
    }

    [Fact]
    public void Should_ShareIdWithAccount_When_ProfileIsMapped()
    {
        var foreignKey = Entity<PlayerProfile>().GetForeignKeys().Should().ContainSingle().Subject;

        foreignKey.PrincipalEntityType.ClrType.Should().Be<ApplicationUser>();
        foreignKey.Properties.Single().Name.Should().Be(nameof(PlayerProfile.Id));
        foreignKey.IsUnique.Should().BeTrue();
        foreignKey.DeleteBehavior.Should().Be(DeleteBehavior.Cascade);
    }

    [Fact]
    public void Should_HaveUniqueNormalizedNickNameIndex_When_ProfileIsMapped()
    {
        var index = Entity<PlayerProfile>().GetIndexes()
            .Should().ContainSingle(i => i.Properties.Single().Name == nameof(PlayerProfile.NormalizedNickName))
            .Subject;

        index.IsUnique.Should().BeTrue();
    }

    [Fact]
    public void Should_LimitColumnLengths_When_ProfileIsMapped()
    {
        var entity = Entity<PlayerProfile>();

        entity.FindProperty(nameof(PlayerProfile.NickName))!.GetMaxLength().Should().Be(Constants.PlayerProfile.NickName.MaxLength);
        entity.FindProperty(nameof(PlayerProfile.NormalizedNickName))!.GetMaxLength()
            .Should().Be(Constants.PlayerProfile.NickName.MaxLength);
        entity.FindProperty(nameof(PlayerProfile.AvatarUrl))!.GetMaxLength()
            .Should().Be(Constants.PlayerProfile.AvatarUrl.MaxLength);
    }

    [Fact]
    public void Should_DeclareNoCheckConstraints_When_ModelIsBuilt()
    {
        Entity<PlayerProfile>().GetCheckConstraints().Should().BeEmpty();
    }
}
