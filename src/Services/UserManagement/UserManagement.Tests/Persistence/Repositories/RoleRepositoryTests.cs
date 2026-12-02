using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shared.Application.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Roles.Queries;
using UserManagement.Tests.Common;

namespace UserManagement.Tests.Persistence.Repositories;

public class RoleRepositoryTests : IDisposable
{
    private readonly SqliteDatabase database = new();
    private readonly ServiceProvider provider;
    private readonly IServiceScope scope;

    public RoleRepositoryTests()
    {
        provider = TestServices.Create(database);
        scope = provider.CreateScope();
    }

    public void Dispose()
    {
        scope.Dispose();
        provider.Dispose();
        database.Dispose();
    }

    private IRoleRepository Roles => scope.ServiceProvider.GetRequiredService<IRoleRepository>();

    // Inserted in reverse order, so a correct page cannot come from insertion order.
    private async Task SeedRoles(int count)
    {
        await using var context = database.CreateContext();
        context.Roles.AddRange(Enumerable.Range(1, count).Reverse().Select(i => Role($"Role{i:D2}")));
        await context.SaveChangesAsync();
    }

    private static IdentityRole<Guid> Role(string name) => new(name)
    {
        Id = Guid.NewGuid(),
        NormalizedName = name.ToUpperInvariant()
    };

    private static GetRolesListQuery Page(int pageNumber, int pageSize) =>
        new() { PageNumber = pageNumber, PageSize = pageSize };

    [Fact]
    public async Task Should_ReturnRequestedPageOrderedByName_When_GettingAllRoles()
    {
        await SeedRoles(12);

        var page = await Roles.GetAll(Page(2, 5));

        page.Results.Select(r => r.Name).Should().Equal("Role06", "Role07", "Role08", "Role09", "Role10");
        page.PageNumber.Should().Be(2);
        page.PageSize.Should().Be(5);
        page.TotalResults.Should().Be(12);
        page.TotalPages.Should().Be(3);
    }

    [Fact]
    public async Task Should_ReturnRemainder_When_GettingLastPartialPage()
    {
        await SeedRoles(12);

        var page = await Roles.GetAll(Page(3, 5));

        page.Results.Select(r => r.Name).Should().Equal("Role11", "Role12");
    }

    [Fact]
    public async Task Should_ReturnEmptyResultsWithTotals_When_PageIsBeyondLast()
    {
        await SeedRoles(3);

        var page = await Roles.GetAll(Page(4, 5));

        page.Results.Should().BeEmpty();
        page.PageNumber.Should().Be(4);
        page.TotalResults.Should().Be(3);
        page.TotalPages.Should().Be(1);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(5, 1)]
    [InlineData(10, 2)]
    [InlineData(11, 3)]
    public async Task Should_RoundTotalPagesUp_When_CountingRoles(int roleCount, long expectedPages)
    {
        await SeedRoles(roleCount);

        var page = await Roles.GetAll(Page(1, 5));

        page.TotalResults.Should().Be(roleCount);
        page.TotalPages.Should().Be(expectedPages);
    }

    [Fact]
    public async Task Should_ReturnStoredRoles_When_GettingAllRoles()
    {
        var admin = Role("Admin");
        await using (var context = database.CreateContext())
        {
            context.Roles.Add(admin);
            await context.SaveChangesAsync();
        }

        var page = await Roles.GetAll(Page(1, 5));

        page.Results.Should().ContainSingle().Which.Id.Should().Be(admin.Id);
    }

    private async Task<IdentityRole<Guid>> SeedRole(string name)
    {
        var role = Role(name);
        await using var context = database.CreateContext();
        context.Roles.Add(role);
        await context.SaveChangesAsync();
        return role;
    }

    [Fact]
    public async Task Should_FindRoleByNameIgnoringCase_When_RoleExists()
    {
        var admin = await SeedRole("Admin");

        var role = await Roles.FindByName("admin");

        role!.Id.Should().Be(admin.Id);
    }

    [Fact]
    public async Task Should_ReturnNull_When_RoleNameDoesNotExist()
    {
        (await Roles.FindByName("Ghost")).Should().BeNull();
    }

    [Fact]
    public async Task Should_ReturnNoNames_When_AllRolesExist()
    {
        await SeedRole("Admin");
        await SeedRole("Player");

        var missing = await Roles.FindMissing(["Admin", "Player"]);

        missing.Should().BeEmpty();
    }

    [Fact]
    public async Task Should_ReturnOnlyMissingNamesAsGiven_When_SomeRolesDoNotExist()
    {
        await SeedRole("Admin");

        var missing = await Roles.FindMissing(["Ghost", "Admin", "phantom"]);

        missing.Should().Equal("Ghost", "phantom");
    }

    [Fact]
    public async Task Should_MatchIgnoringCase_When_FindingMissingRoles()
    {
        await SeedRole("Admin");

        var missing = await Roles.FindMissing(["admin", "ADMIN"]);

        missing.Should().BeEmpty();
    }

    [Fact]
    public async Task Should_StoreRoleWithNormalizedName_When_RoleIsCreated()
    {
        var result = await Roles.Create("Admin");

        result.Succeeded.Should().BeTrue();
        await using var context = database.CreateContext();
        var role = await context.Roles.SingleAsync();
        role.Name.Should().Be("Admin");
        role.NormalizedName.Should().Be("ADMIN");
    }

    [Fact]
    public async Task Should_Fail_When_CreatedRoleNameIsTaken()
    {
        await SeedRole("Admin");

        var result = await Roles.Create("ADMIN");

        result.Succeeded.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Code == nameof(IdentityErrorDescriber.DuplicateRoleName));
    }

    [Fact]
    public async Task Should_RenameRole_When_RoleExists()
    {
        var admin = await SeedRole("Admin");

        var result = await Roles.Rename("Admin", "Moderator");

        result.Succeeded.Should().BeTrue();
        await using var context = database.CreateContext();
        var role = await context.Roles.SingleAsync();
        role.Id.Should().Be(admin.Id);
        role.Name.Should().Be("Moderator");
        role.NormalizedName.Should().Be("MODERATOR");
    }

    [Fact]
    public async Task Should_ThrowNotFound_When_RenamedRoleDoesNotExist()
    {
        await SeedRole("Admin");

        var act = () => Roles.Rename("Ghost", "Moderator");

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Entity Role (Ghost) not found");
        await using var context = database.CreateContext();
        (await context.Roles.SingleAsync()).Name.Should().Be("Admin");
    }

    [Fact]
    public async Task Should_DeleteRole_When_RoleExists()
    {
        await SeedRole("Admin");
        var player = await SeedRole("Player");

        var result = await Roles.Delete("Admin");

        result.Succeeded.Should().BeTrue();
        await using var context = database.CreateContext();
        (await context.Roles.Select(r => r.Id).ToListAsync()).Should().Equal(player.Id);
    }

    [Fact]
    public async Task Should_ThrowNotFound_When_DeletedRoleDoesNotExist()
    {
        await SeedRole("Admin");

        var act = () => Roles.Delete("Ghost");

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Entity Role (Ghost) not found");
        await using var context = database.CreateContext();
        (await context.Roles.CountAsync()).Should().Be(1);
    }
}
