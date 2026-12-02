using Microsoft.AspNetCore.Identity;
using Shared.Application.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Users.Commands.RemoveUser;
using UserManagement.Application.Users.Commands.UpdatePassword;
using UserManagement.Application.Users.Commands.UpdateUser;
using UserManagement.Application.Users.Responses;

namespace UserManagement.Tests.Commands.Users;

public class UserAccountCommandHandlersTests
{
    private readonly IUserRepository accounts = Substitute.For<IUserRepository>();
    private readonly UserResponse neo = new() { Id = Guid.NewGuid(), UserName = "neo" };

    private void GivenNeoExists() => accounts.FindByName("neo").Returns(neo);

    [Fact]
    public async Task Should_UpdateEmail_When_UserExists()
    {
        GivenNeoExists();
        accounts.UpdateEmail(neo.Id, "neo@example.com").Returns(IdentityResult.Success);
        var handler = new UpdateUserCommandHandler(accounts);

        var result = await handler.Handle(
            new UpdateUserCommand { UserName = "neo", Email = "neo@example.com" },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        await accounts.Received(1).UpdateEmail(neo.Id, "neo@example.com");
    }

    [Fact]
    public async Task Should_ThrowNotFound_When_UpdatedUserDoesNotExist()
    {
        var handler = new UpdateUserCommandHandler(accounts);

        var act = () => handler.Handle(new UpdateUserCommand { UserName = "ghost" }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Entity User (ghost) not found");
        await accounts.DidNotReceiveWithAnyArgs().UpdateEmail(default, default);
    }

    [Fact]
    public async Task Should_ChangePassword_When_UserExists()
    {
        GivenNeoExists();
        accounts.ChangePassword(neo.Id, "old", "new").Returns(IdentityResult.Success);
        var handler = new UpdatePasswordCommandHandler(accounts);

        var result = await handler.Handle(
            new UpdatePasswordCommand { UserName = "neo", CurrentPassword = "old", NewPassword = "new" },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();
    }

    [Fact]
    public async Task Should_PassIdentityFailure_When_PasswordChangeFails()
    {
        GivenNeoExists();
        var failure = IdentityResult.Failed(new IdentityError { Code = "PasswordMismatch" });
        accounts.ChangePassword(neo.Id, "wrong", "new").Returns(failure);
        var handler = new UpdatePasswordCommandHandler(accounts);

        var result = await handler.Handle(
            new UpdatePasswordCommand { UserName = "neo", CurrentPassword = "wrong", NewPassword = "new" },
            CancellationToken.None);

        result.Should().BeSameAs(failure);
    }

    [Fact]
    public async Task Should_ThrowNotFound_When_PasswordUserDoesNotExist()
    {
        var handler = new UpdatePasswordCommandHandler(accounts);

        var act = () => handler.Handle(
            new UpdatePasswordCommand { UserName = "ghost", CurrentPassword = "a", NewPassword = "b" },
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Entity User (ghost) not found");
        await accounts.DidNotReceiveWithAnyArgs().ChangePassword(default, default!, default!);
    }

    [Fact]
    public async Task Should_DeleteUser_When_UserIdExists()
    {
        accounts.FindById(neo.Id).Returns(neo);
        accounts.Delete(neo.Id).Returns(IdentityResult.Success);
        var handler = new RemoveUserCommandHandler(accounts);

        var result = await handler.Handle(new RemoveUserCommand { Id = neo.Id }, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
    }

    [Fact]
    public async Task Should_ThrowNotFound_When_DeletedUserIdDoesNotExist()
    {
        var handler = new RemoveUserCommandHandler(accounts);

        var act = () => handler.Handle(new RemoveUserCommand { Id = Guid.NewGuid() }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        await accounts.DidNotReceiveWithAnyArgs().Delete(default);
    }
}
