using Microsoft.AspNetCore.Identity;
using Shared.Application.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Users.Commands.UpdateUserRoles;
using UserManagement.Application.Users.Responses;

namespace UserManagement.Tests.Commands.Users;

public class UpdateUserRolesCommandHandlerTests
{
    private readonly IUserRepository users = Substitute.For<IUserRepository>();
    private readonly IUserManagementContext context = Substitute.For<IUserManagementContext>();
    private readonly IApplicationTransaction transaction = Substitute.For<IApplicationTransaction>();
    private readonly UserResponse neo = new() { Id = Guid.NewGuid(), UserName = "neo" };

    public UpdateUserRolesCommandHandlerTests()
    {
        context.BeginTransaction(Arg.Any<CancellationToken>()).Returns(transaction);
        users.FindByName("neo", Arg.Any<CancellationToken>()).Returns(neo);
        users.AddToRoles(default, default!, default).ReturnsForAnyArgs(IdentityResult.Success);
        users.RemoveFromRoles(default, default!, default).ReturnsForAnyArgs(IdentityResult.Success);
    }

    private UpdateUserRolesCommandHandler Handler => new(users, context);

    private static UpdateUserRolesCommand Command(string[]? rolesToAdd, string[]? rolesToRemove) => new()
    {
        UserName = "neo",
        RolesToAdd = rolesToAdd,
        RolesToRemove = rolesToRemove
    };

    private static IEnumerable<string> Roles(params string[] expected)
    {
        return Arg.Is<IEnumerable<string>>(roles => roles.SequenceEqual(expected));
    }

    [Fact]
    public async Task Should_ThrowNotFoundWithoutTransaction_When_UserDoesNotExist()
    {
        var command = new UpdateUserRolesCommand { UserName = "ghost", RolesToAdd = ["Admin"] };

        var act = () => Handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Entity User (ghost) not found");
        await context.DidNotReceiveWithAnyArgs().BeginTransaction();
        await users.DidNotReceiveWithAnyArgs().AddToRoles(default, default!);
        await users.DidNotReceiveWithAnyArgs().RemoveFromRoles(default, default!);
    }

    [Fact]
    public async Task Should_OnlyAddRolesAndCommit_When_OnlyRolesToAddAreSet()
    {
        var result = await Handler.Handle(Command(["Admin", "Player"], null), CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        await users.Received(1).AddToRoles(neo.Id, Roles("Admin", "Player"), Arg.Any<CancellationToken>());
        await users.DidNotReceiveWithAnyArgs().RemoveFromRoles(default, default!);
        await transaction.Received(1).Commit(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_OnlyRemoveRolesAndCommit_When_OnlyRolesToRemoveAreSet()
    {
        var result = await Handler.Handle(Command(null, ["Guest"]), CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        await users.DidNotReceiveWithAnyArgs().AddToRoles(default, default!);
        await users.Received(1).RemoveFromRoles(neo.Id, Roles("Guest"), Arg.Any<CancellationToken>());
        await transaction.Received(1).Commit(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_AddThenRemoveInsideTransaction_When_BothListsAreSet()
    {
        var result = await Handler.Handle(Command(["Admin"], ["Guest"]), CancellationToken.None);

        result.Should().BeSameAs(IdentityResult.Success);
        Received.InOrder(() =>
        {
            context.BeginTransaction(Arg.Any<CancellationToken>());
            users.AddToRoles(neo.Id, Roles("Admin"), Arg.Any<CancellationToken>());
            users.RemoveFromRoles(neo.Id, Roles("Guest"), Arg.Any<CancellationToken>());
            transaction.Commit(Arg.Any<CancellationToken>());
        });
        await transaction.DidNotReceiveWithAnyArgs().Rollback();
        await transaction.Received(1).DisposeAsync();
    }

    [Fact]
    public async Task Should_PassCancellationToken_When_UpdatingRoles()
    {
        using var cancellation = new CancellationTokenSource();

        await Handler.Handle(Command(["Admin"], ["Guest"]), cancellation.Token);

        await users.Received(1).FindByName("neo", cancellation.Token);
        await context.Received(1).BeginTransaction(cancellation.Token);
        await users.Received(1).AddToRoles(neo.Id, Arg.Any<IEnumerable<string>>(), cancellation.Token);
        await users.Received(1).RemoveFromRoles(neo.Id, Arg.Any<IEnumerable<string>>(), cancellation.Token);
        await transaction.Received(1).Commit(cancellation.Token);
    }

    [Fact]
    public async Task Should_RollBackWithoutRemoving_When_AddingRolesFails()
    {
        var failure = IdentityResult.Failed(new IdentityError { Code = "UserAlreadyInRole" });
        users.AddToRoles(default, default!, default).ReturnsForAnyArgs(failure);

        var result = await Handler.Handle(Command(["Admin"], ["Guest"]), CancellationToken.None);

        result.Should().BeSameAs(failure);
        await users.DidNotReceiveWithAnyArgs().RemoveFromRoles(default, default!);
        await transaction.Received(1).Rollback(Arg.Any<CancellationToken>());
        await transaction.DidNotReceiveWithAnyArgs().Commit();
        await transaction.Received(1).DisposeAsync();
    }

    [Fact]
    public async Task Should_RollBack_When_RemovingRolesFails()
    {
        var failure = IdentityResult.Failed(new IdentityError { Code = "UserNotInRole" });
        users.RemoveFromRoles(default, default!, default).ReturnsForAnyArgs(failure);

        var result = await Handler.Handle(Command(["Admin"], ["Guest"]), CancellationToken.None);

        result.Should().BeSameAs(failure);
        await users.Received(1).AddToRoles(neo.Id, Roles("Admin"), Arg.Any<CancellationToken>());
        await transaction.Received(1).Rollback(Arg.Any<CancellationToken>());
        await transaction.DidNotReceiveWithAnyArgs().Commit();
        await transaction.Received(1).DisposeAsync();
    }

    [Fact]
    public async Task Should_RollBackWithoutTokenAndRethrow_When_RepositoryThrows()
    {
        using var cancellation = new CancellationTokenSource();
        users.AddToRoles(default, default!, default)
            .ReturnsForAnyArgs(Task.FromException<IdentityResult>(new InvalidOperationException("Role Ghost does not exist")));

        var act = () => Handler.Handle(Command(["Ghost"], ["Guest"]), cancellation.Token);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("Role Ghost does not exist");
        await users.DidNotReceiveWithAnyArgs().RemoveFromRoles(default, default!);
        await transaction.Received(1).Rollback(CancellationToken.None);
        await transaction.DidNotReceiveWithAnyArgs().Commit();
        await transaction.Received(1).DisposeAsync();
    }
}
