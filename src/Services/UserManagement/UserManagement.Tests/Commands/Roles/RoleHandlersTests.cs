using Microsoft.AspNetCore.Identity;
using Shared.Application.Exceptions;
using Shared.Application.Models.Common.Responses;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Roles.Commands.CreateRole;
using UserManagement.Application.Roles.Commands.RemoveRole;
using UserManagement.Application.Roles.Commands.UpdateRole;
using UserManagement.Application.Roles.Queries;

namespace UserManagement.Tests.Commands.Roles;

public class RoleHandlersTests
{
    private readonly IRoleRepository roles = Substitute.For<IRoleRepository>();
    private readonly IdentityRole<Guid> admin = new("Admin") { Id = Guid.NewGuid() };
    private readonly CancellationTokenSource cancellation = new();

    public RoleHandlersTests()
    {
        // IdentityRole has only virtual members, so NSubstitute would auto-return a fake role instead of null.
        roles.FindByName(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((IdentityRole<Guid>?)null);
    }

    [Fact]
    public async Task Should_ReturnRepositoryResult_When_CreatingRole()
    {
        var failure = IdentityResult.Failed(new IdentityError { Code = "DuplicateRoleName" });
        roles.Create("Admin", cancellation.Token).Returns(failure);

        var result = await new CreateRoleCommandHandler(roles)
            .Handle(new CreateRoleCommand { RoleName = "Admin" }, cancellation.Token);

        result.Should().BeSameAs(failure);
        await roles.Received(1).Create("Admin", cancellation.Token);
    }

    [Fact]
    public async Task Should_ReturnRepositoryResult_When_RenamingRole()
    {
        var failure = IdentityResult.Failed(new IdentityError { Code = "DuplicateRoleName" });
        roles.Rename("Admin", "Moderator", cancellation.Token).Returns(failure);

        var result = await new UpdateRoleCommandHandler(roles).Handle(
            new UpdateRoleCommand { CurrentRoleName = "Admin", NewRoleName = "Moderator" },
            cancellation.Token);

        result.Should().BeSameAs(failure);
        await roles.Received(1).Rename("Admin", "Moderator", cancellation.Token);
    }

    [Fact]
    public async Task Should_ReturnRepositoryResult_When_RemovingRole()
    {
        roles.Delete("Admin", cancellation.Token).Returns(IdentityResult.Success);

        var result = await new RemoveRoleCommandHandler(roles)
            .Handle(new RemoveRoleCommand { RoleName = "Admin" }, cancellation.Token);

        result.Succeeded.Should().BeTrue();
        await roles.Received(1).Delete("Admin", cancellation.Token);
    }

    [Fact]
    public async Task Should_ReturnRole_When_RoleExists()
    {
        roles.FindByName("Admin", cancellation.Token).Returns(admin);

        var role = await new GetRoleQueryHandler(roles)
            .Handle(new GetRoleQuery { RoleName = "Admin" }, cancellation.Token);

        role.Should().BeSameAs(admin);
    }

    [Fact]
    public async Task Should_ThrowNotFound_When_RoleDoesNotExist()
    {
        var act = () => new GetRoleQueryHandler(roles)
            .Handle(new GetRoleQuery { RoleName = "Ghost" }, cancellation.Token);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*Role*Ghost*");
    }

    [Fact]
    public async Task Should_ReturnRepositoryPageForSameQuery_When_ListingRoles()
    {
        var query = new GetRolesListQuery { PageNumber = 1, PageSize = 5 };
        var page = new GetPagedResponse<IdentityRole<Guid>>
        {
            PageNumber = 1,
            PageSize = 5,
            TotalResults = 1,
            TotalPages = 1,
            Results = [admin]
        };
        roles.GetAll(Arg.Is<GetRolesListQuery>(q => ReferenceEquals(q, query)), cancellation.Token).Returns(page);

        var result = await new GetRolesListQueryHandler(roles).Handle(query, cancellation.Token);

        result.Should().BeSameAs(page);
        await roles.Received(1).GetAll(Arg.Any<GetRolesListQuery>(), Arg.Any<CancellationToken>());
    }
}
