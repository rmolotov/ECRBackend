using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shared.Application.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Users.Queries;
using UserManagement.Application.Users.Responses;
using UserManagement.Persistence.Models;
using UserManagement.Tests.Common;

namespace UserManagement.Tests.Persistence.Repositories;

public class UserRepositoryTests : IDisposable
{
    private const string Password = "P@ssw0rd!";

    private readonly SqliteDatabase database = new();
    private readonly ServiceProvider provider;
    private readonly IServiceScope scope;

    public UserRepositoryTests()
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

    private IUserRepository Accounts => scope.ServiceProvider.GetRequiredService<IUserRepository>();

    private async Task<Guid> CreateUser(string userName, string? email = null)
    {
        var (result, id) = await Accounts.Create(userName, email, Password);
        result.Succeeded.Should().BeTrue();
        return id;
    }

    [Fact]
    public async Task Should_ReturnGeneratedGuid_When_UserIsCreated()
    {
        var (result, id) = await Accounts.Create("neo", "neo@example.com", Password);

        result.Succeeded.Should().BeTrue();
        id.Should().NotBeEmpty();
        await using var context = database.CreateContext();
        (await context.Users.SingleAsync()).Id.Should().Be(id);
    }

    [Fact]
    public async Task Should_Fail_When_UserNameIsTaken()
    {
        await CreateUser("neo");

        var (result, _) = await Accounts.Create("NEO", null, Password);

        result.Succeeded.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Code == nameof(IdentityErrorDescriber.DuplicateUserName));
    }

    [Fact]
    public async Task Should_Fail_When_PasswordIsWeak()
    {
        var (result, _) = await Accounts.Create("neo", null, "123");

        result.Succeeded.Should().BeFalse();
    }

    [Fact]
    public async Task Should_FindUserByNameIgnoringCase_When_UserExists()
    {
        var id = await CreateUser("neo", "neo@example.com");

        var user = await Accounts.FindByName("NEO");

        user.Should().BeEquivalentTo(new { Id = id, UserName = "neo", Email = "neo@example.com", EmailConfirmed = false });
    }

    [Fact]
    public async Task Should_ReturnNull_When_UserNameDoesNotExist()
    {
        (await Accounts.FindByName("ghost")).Should().BeNull();
    }

    [Fact]
    public async Task Should_FindUserById_When_UserExists()
    {
        var id = await CreateUser("neo");

        (await Accounts.FindById(id))!.UserName.Should().Be("neo");
    }

    [Fact]
    public async Task Should_ReturnNull_When_UserIdDoesNotExist()
    {
        (await Accounts.FindById(Guid.NewGuid())).Should().BeNull();
    }

    // Inserted in reverse order, so a correct page cannot come from insertion order.
    private async Task SeedUsers(int count)
    {
        await using var context = database.CreateContext();
        context.Users.AddRange(Enumerable.Range(1, count).Reverse().Select(i => TestData.User($"user{i:D2}")));
        await context.SaveChangesAsync();
    }

    private static GetUsersListQuery Page(int pageNumber, int pageSize) =>
        new() { PageNumber = pageNumber, PageSize = pageSize };

    [Fact]
    public async Task Should_ReturnRequestedPageOrderedByUserName_When_GettingAllUsers()
    {
        await SeedUsers(12);

        var page = await Accounts.GetAll(Page(2, 5));

        page.Results.Select(u => u.UserName).Should().Equal("user06", "user07", "user08", "user09", "user10");
        page.PageNumber.Should().Be(2);
        page.PageSize.Should().Be(5);
        page.TotalResults.Should().Be(12);
        page.TotalPages.Should().Be(3);
    }

    [Fact]
    public async Task Should_ReturnRemainder_When_GettingLastPartialPage()
    {
        await SeedUsers(12);

        var page = await Accounts.GetAll(Page(3, 5));

        page.Results.Select(u => u.UserName).Should().Equal("user11", "user12");
        page.TotalPages.Should().Be(3);
    }

    [Fact]
    public async Task Should_ReturnEmptyResultsWithTotals_When_PageIsBeyondLast()
    {
        await SeedUsers(3);

        var page = await Accounts.GetAll(Page(4, 5));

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
    public async Task Should_RoundTotalPagesUp_When_CountingUsers(int userCount, long expectedPages)
    {
        await SeedUsers(userCount);

        var page = await Accounts.GetAll(Page(1, 5));

        page.TotalResults.Should().Be(userCount);
        page.TotalPages.Should().Be(expectedPages);
    }

    [Fact]
    public async Task Should_ProjectAccountFields_When_GettingAllUsers()
    {
        var neo = TestData.User("neo");
        neo.Email = "neo@example.com";
        neo.EmailConfirmed = true;
        await using (var context = database.CreateContext())
        {
            context.Users.Add(neo);
            await context.SaveChangesAsync();
        }

        var page = await Accounts.GetAll(Page(1, 5));

        page.Results.Should().ContainSingle().Which.Should().BeEquivalentTo(new UserResponse
        {
            Id = neo.Id,
            UserName = "neo",
            Email = "neo@example.com",
            EmailConfirmed = true
        });
    }

    [Fact]
    public async Task Should_UpdateEmailAndNormalizedEmail_When_EmailIsSet()
    {
        var id = await CreateUser("neo", "old@example.com");

        var result = await Accounts.UpdateEmail(id, "new@example.com");

        result.Succeeded.Should().BeTrue();
        await using var context = database.CreateContext();
        var user = await context.Users.SingleAsync();
        user.Email.Should().Be("new@example.com");
        user.NormalizedEmail.Should().Be("NEW@EXAMPLE.COM");
    }

    [Fact(Skip = "Open question: UpdateEmail assigns Email directly, so EmailConfirmed of the old address " +
                 "carries over to the new one. UserManager.SetEmailAsync would reset it, but whether an admin " +
                 "(ECR.Api) change must require re-confirmation is a product decision.")]
    public async Task Should_ResetEmailConfirmation_When_EmailIsChanged()
    {
        var id = await CreateUser("neo", "old@example.com");
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await users.FindByIdAsync(id.ToString());
        user!.EmailConfirmed = true;
        await users.UpdateAsync(user);

        await Accounts.UpdateEmail(id, "new@example.com");

        await using var check = database.CreateContext();
        (await check.Users.SingleAsync()).EmailConfirmed.Should().BeFalse();
    }

    [Fact]
    public async Task Should_KeepEmail_When_NewEmailIsNull()
    {
        var id = await CreateUser("neo", "neo@example.com");

        await Accounts.UpdateEmail(id, null);

        (await Accounts.FindById(id))!.Email.Should().Be("neo@example.com");
    }

    [Fact]
    public async Task Should_ChangePassword_When_CurrentPasswordIsCorrect()
    {
        var id = await CreateUser("neo");

        var result = await Accounts.ChangePassword(id, Password, "N3wP@ssword!");

        result.Succeeded.Should().BeTrue();
    }

    [Fact]
    public async Task Should_FailPasswordChange_When_CurrentPasswordIsWrong()
    {
        var id = await CreateUser("neo");

        var result = await Accounts.ChangePassword(id, "wrong", "N3wP@ssword!");

        result.Succeeded.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Code == nameof(IdentityErrorDescriber.PasswordMismatch));
    }

    [Fact]
    public async Task Should_AddAndRemoveRoles_When_RolesExist()
    {
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        await roles.CreateAsync(new IdentityRole<Guid>("Admin"));
        await roles.CreateAsync(new IdentityRole<Guid>("Player"));
        var id = await CreateUser("neo");
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        (await Accounts.AddToRoles(id, ["Admin", "Player"])).Succeeded.Should().BeTrue();
        (await Accounts.RemoveFromRoles(id, ["Admin"])).Succeeded.Should().BeTrue();

        var user = await users.FindByIdAsync(id.ToString());
        (await users.GetRolesAsync(user!)).Should().Equal("Player");
    }

    [Fact]
    public async Task Should_Throw_When_AddingRoleThatDoesNotExist()
    {
        var id = await CreateUser("neo");

        var act = () => Accounts.AddToRoles(id, ["Ghost"]);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Theory]
    [InlineData("update")]
    [InlineData("password")]
    [InlineData("addRoles")]
    [InlineData("removeRoles")]
    [InlineData("delete")]
    public async Task Should_ThrowNotFound_When_UserDoesNotExist(string operation)
    {
        var id = Guid.NewGuid();

        Func<Task> act = operation switch
        {
            "update" => () => Accounts.UpdateEmail(id, "x@example.com"),
            "password" => () => Accounts.ChangePassword(id, Password, Password),
            "addRoles" => () => Accounts.AddToRoles(id, ["Admin"]),
            "removeRoles" => () => Accounts.RemoveFromRoles(id, ["Admin"]),
            _ => () => Accounts.Delete(id)
        };

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Should_DeleteAccountWithProfile_When_UserIsDeleted()
    {
        await using var context = database.CreateContext();
        var neo = await context.AddPlayer("Neo");
        var trinity = await context.AddPlayer("Trinity");

        var result = await Accounts.Delete(neo.Id);

        result.Succeeded.Should().BeTrue();
        await using var check = database.CreateContext();
        (await check.Users.AnyAsync(u => u.Id == neo.Id)).Should().BeFalse();
        (await check.PlayerProfiles.Select(p => p.Id).ToListAsync()).Should().Equal(trinity.Id);
    }
}
