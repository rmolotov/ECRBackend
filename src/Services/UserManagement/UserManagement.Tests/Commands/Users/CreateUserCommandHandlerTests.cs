using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shared.Application.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Profiles.Commands.CreatePlayerProfile;
using UserManagement.Application.Users.Commands.CreateUser;
using UserManagement.Tests.Common;

namespace UserManagement.Tests.Commands.Users;

public class CreateUserCommandHandlerTests
{
    private readonly IUserRepository accounts = Substitute.For<IUserRepository>();
    private readonly IUserManagementContext context = Substitute.For<IUserManagementContext>();
    private readonly IApplicationTransaction transaction = Substitute.For<IApplicationTransaction>();
    private readonly ISender sender = Substitute.For<ISender>();
    private readonly Guid userId = Guid.Parse("0f8fad5b-d9cb-469f-a165-70867728950e");

    public CreateUserCommandHandlerTests()
    {
        context.BeginTransaction(Arg.Any<CancellationToken>()).Returns(transaction);
    }

    private CreateUserCommandHandler Handler => new(accounts, context, sender);

    private static CreateUserCommand Command(string? nickName = null) => new()
    {
        UserName = "neo",
        Email = "neo@example.com",
        Password = "P@ssw0rd!",
        NickName = nickName
    };

    private void GivenAccountIsCreated() =>
        accounts.Create(default!, default, default!, default).ReturnsForAnyArgs((IdentityResult.Success, userId));

    [Fact]
    public async Task Should_CreateProfileWithGivenNickNameAndCommit_When_AccountIsCreated()
    {
        accounts.Create("neo", "neo@example.com", "P@ssw0rd!", Arg.Any<CancellationToken>())
            .Returns((IdentityResult.Success, userId));

        var result = await Handler.Handle(Command("Neo"), CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        await sender.Received(1).Send(
            Arg.Is<CreatePlayerProfileCommand>(c => c.UserId == userId && c.NickName == "Neo"),
            Arg.Any<CancellationToken>());
        Received.InOrder(() =>
        {
            context.BeginTransaction(Arg.Any<CancellationToken>());
            accounts.Create("neo", "neo@example.com", "P@ssw0rd!", Arg.Any<CancellationToken>());
            sender.Send(Arg.Any<CreatePlayerProfileCommand>(), Arg.Any<CancellationToken>());
            transaction.Commit(Arg.Any<CancellationToken>());
        });
        await transaction.DidNotReceiveWithAnyArgs().Rollback();
        await transaction.Received(1).DisposeAsync();
    }

    [Fact]
    public async Task Should_CreateProfileWithDefaultNickName_When_NickNameIsNull()
    {
        GivenAccountIsCreated();

        await Handler.Handle(Command(), CancellationToken.None);

        await sender.Received(1).Send(
            Arg.Is<CreatePlayerProfileCommand>(c => c.NickName == "Player0f8fad5b"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_PassCancellationToken_When_CreatingAccountAndProfile()
    {
        GivenAccountIsCreated();
        using var cancellation = new CancellationTokenSource();

        await Handler.Handle(Command("Neo"), cancellation.Token);

        await context.Received(1).BeginTransaction(cancellation.Token);
        await accounts.Received(1).Create("neo", "neo@example.com", "P@ssw0rd!", cancellation.Token);
        await sender.Received(1).Send(Arg.Any<CreatePlayerProfileCommand>(), cancellation.Token);
        await transaction.Received(1).Commit(cancellation.Token);
    }

    [Fact]
    public async Task Should_RollBackAndReturnIdentityFailure_When_AccountCreationFails()
    {
        var failure = IdentityResult.Failed(new IdentityError { Code = "DuplicateUserName" });
        accounts.Create(default!, default, default!, default).ReturnsForAnyArgs((failure, Guid.Empty));

        var result = await Handler.Handle(Command("Neo"), CancellationToken.None);

        result.Should().BeSameAs(failure);
        await sender.DidNotReceiveWithAnyArgs().Send(Arg.Any<CreatePlayerProfileCommand>(), default);
        await transaction.Received(1).Rollback(Arg.Any<CancellationToken>());
        await transaction.DidNotReceiveWithAnyArgs().Commit();
        await transaction.Received(1).DisposeAsync();
    }

    [Fact]
    public async Task Should_RollBackAndRethrow_When_ProfileCreationFails()
    {
        GivenAccountIsCreated();
        sender.Send(Arg.Any<CreatePlayerProfileCommand>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new ConflictException("taken")));

        var act = () => Handler.Handle(Command("Neo"), CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
        await transaction.Received(1).Rollback(Arg.Any<CancellationToken>());
        await transaction.DidNotReceiveWithAnyArgs().Commit();
        await transaction.Received(1).DisposeAsync();
    }

    [Fact]
    public async Task Should_RollBackWithoutRequestToken_When_RequestIsCancelled()
    {
        using var cancellation = new CancellationTokenSource();
        accounts.Create(default!, default, default!, default)
            .ReturnsForAnyArgs<Task<(IdentityResult, Guid)>>(_ => throw new OperationCanceledException(cancellation.Token));

        var act = () => Handler.Handle(Command("Neo"), cancellation.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
        await transaction.Received(1).Rollback(CancellationToken.None);
        await transaction.DidNotReceiveWithAnyArgs().Commit();
    }
}

// Full pipeline (MediatR + validators + Identity + EF on SQLite): checks the account/profile transaction for real.
public class CreateUserCommandPipelineTests : IDisposable
{
    private readonly SqliteDatabase database = new();
    private readonly ServiceProvider provider;

    public CreateUserCommandPipelineTests()
    {
        provider = TestServices.Create(database);
    }

    public void Dispose()
    {
        provider.Dispose();
        database.Dispose();
    }

    private async Task Send(CreateUserCommand command)
    {
        using var scope = provider.CreateScope();
        var result = await scope.ServiceProvider.GetRequiredService<ISender>().Send(command);
        result.Succeeded.Should().BeTrue();
    }

    [Fact]
    public async Task Should_CreateAccountAndProfileWithSameId_When_CommandIsValid()
    {
        await Send(new CreateUserCommand { UserName = "neo", Password = "P@ssw0rd!", NickName = "Neo" });

        await using var context = database.CreateContext();
        var user = await context.Users.SingleAsync();
        var profile = await context.PlayerProfiles.SingleAsync();
        profile.Id.Should().Be(user.Id);
        profile.NickName.Should().Be("Neo");
    }

    [Fact]
    public async Task Should_RollBackAccount_When_NickNameIsTaken()
    {
        await Send(new CreateUserCommand { UserName = "neo", Password = "P@ssw0rd!", NickName = "Neo" });

        using var scope = provider.CreateScope();
        var act = () => scope.ServiceProvider.GetRequiredService<ISender>()
            .Send(new CreateUserCommand { UserName = "neo2", Password = "P@ssw0rd!", NickName = "NEO" });

        await act.Should().ThrowAsync<ConflictException>();
        await using var context = database.CreateContext();
        (await context.Users.Select(u => u.UserName).ToListAsync()).Should().Equal("neo");
        (await context.PlayerProfiles.CountAsync()).Should().Be(1);
    }
}
