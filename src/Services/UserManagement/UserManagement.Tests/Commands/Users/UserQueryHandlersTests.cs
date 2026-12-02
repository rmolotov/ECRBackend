using Shared.Application.Models.Common.Responses;
using Shared.Application.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Users.Queries;
using UserManagement.Application.Users.Responses;

namespace UserManagement.Tests.Commands.Users;

public class UserQueryHandlersTests
{
    private readonly IUserRepository accounts = Substitute.For<IUserRepository>();

    [Fact]
    public async Task Should_ReturnUser_When_UserNameExists()
    {
        var neo = new UserResponse { Id = Guid.NewGuid(), UserName = "neo" };
        accounts.FindByName("neo").Returns(neo);

        var result = await new GetUserQueryHandler(accounts).Handle(new GetUserQuery { UserName = "neo" }, CancellationToken.None);

        result.Should().BeSameAs(neo);
    }

    [Fact]
    public async Task Should_ThrowNotFound_When_UserNameDoesNotExist()
    {
        var act = () => new GetUserQueryHandler(accounts).Handle(new GetUserQuery { UserName = "ghost" }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*User*ghost*");
    }

    [Fact]
    public async Task Should_ReturnUser_When_UserIdExists()
    {
        var neo = new UserResponse { Id = Guid.NewGuid(), UserName = "neo" };
        accounts.FindById(neo.Id).Returns(neo);

        var result = await new GetUserByIdQueryHandler(accounts)
            .Handle(new GetUserByIdQuery { Id = neo.Id }, CancellationToken.None);

        result.Should().BeSameAs(neo);
    }

    [Fact]
    public async Task Should_ThrowNotFound_When_UserIdDoesNotExist()
    {
        var act = () => new GetUserByIdQueryHandler(accounts)
            .Handle(new GetUserByIdQuery { Id = Guid.NewGuid() }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Should_ReturnServicePageForSameQuery_When_ListingUsers()
    {
        var query = new GetUsersListQuery { PageNumber = 2, PageSize = 5 };
        var page = new GetPagedResponse<UserResponse>
        {
            PageNumber = 2,
            PageSize = 5,
            TotalResults = 6,
            TotalPages = 2,
            Results = [new UserResponse { Id = Guid.NewGuid(), UserName = "neo" }]
        };
        using var cancellation = new CancellationTokenSource();
        accounts.GetAll(Arg.Is<GetUsersListQuery>(q => ReferenceEquals(q, query)), cancellation.Token).Returns(page);

        var result = await new GetUsersListQueryHandler(accounts).Handle(query, cancellation.Token);

        result.Should().BeSameAs(page);
        await accounts.Received(1).GetAll(Arg.Any<GetUsersListQuery>(), Arg.Any<CancellationToken>());
    }
}
