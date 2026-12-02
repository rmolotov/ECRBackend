using FluentValidation.TestHelper;
using UserManagement.Application.Common;
using UserManagement.Application.Roles.Commands.CreateRole;
using UserManagement.Application.Roles.Commands.RemoveRole;
using UserManagement.Application.Roles.Commands.UpdateRole;
using UserManagement.Application.Roles.Queries;

namespace UserManagement.Tests.Validation.Roles;

public class CreateRoleCommandValidatorTests
{
    private readonly CreateRoleCommandValidator validator = new();

    [Fact]
    public void Should_Pass_When_RoleNameIsSet()
    {
        validator.TestValidate(new CreateRoleCommand { RoleName = "Admin" }).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Should_Fail_When_RoleNameIsEmpty(string? roleName)
    {
        validator.TestValidate(new CreateRoleCommand { RoleName = roleName! }).ShouldHaveValidationErrorFor(c => c.RoleName);
    }

    [Fact]
    public void Should_Fail_When_RoleNameIsTooLong()
    {
        validator.TestValidate(new CreateRoleCommand { RoleName = new string('r', IdentityRules.NameMaxLength + 1) })
            .ShouldHaveValidationErrorFor(c => c.RoleName);
    }
}

public class UpdateRoleCommandValidatorTests
{
    private readonly UpdateRoleCommandValidator validator = new();

    [Fact]
    public void Should_Pass_When_BothNamesAreSet()
    {
        validator.TestValidate(new UpdateRoleCommand { CurrentRoleName = "Admin", NewRoleName = "Moderator" })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_CurrentRoleNameIsEmpty()
    {
        validator.TestValidate(new UpdateRoleCommand { CurrentRoleName = "", NewRoleName = "Moderator" })
            .ShouldHaveValidationErrorFor(c => c.CurrentRoleName);
    }

    [Fact]
    public void Should_Fail_When_NewRoleNameIsEmpty()
    {
        validator.TestValidate(new UpdateRoleCommand { CurrentRoleName = "Admin", NewRoleName = "" })
            .ShouldHaveValidationErrorFor(c => c.NewRoleName);
    }
}

public class RemoveRoleCommandValidatorTests
{
    private readonly RemoveRoleCommandValidator validator = new();

    [Fact]
    public void Should_Pass_When_RoleNameIsSet()
    {
        validator.TestValidate(new RemoveRoleCommand { RoleName = "Admin" }).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Should_Fail_When_RoleNameIsEmpty(string? roleName)
    {
        validator.TestValidate(new RemoveRoleCommand { RoleName = roleName }).ShouldHaveValidationErrorFor(c => c.RoleName);
    }
}

public class GetRoleQueryValidatorTests
{
    private readonly GetRoleQueryValidator validator = new();

    [Fact]
    public void Should_Pass_When_RoleNameIsSet()
    {
        validator.TestValidate(new GetRoleQuery { RoleName = "Admin" }).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Should_Fail_When_RoleNameIsEmpty(string? roleName)
    {
        validator.TestValidate(new GetRoleQuery { RoleName = roleName }).ShouldHaveValidationErrorFor(q => q.RoleName);
    }
}

public class GetRolesListQueryValidatorTests
{
    private readonly GetRolesListQueryValidator validator = new();

    [Theory]
    [InlineData(1, 5)]
    [InlineData(1, 1000)]
    [InlineData(1000, 5)]
    [InlineData(1000, 1000)]
    public void Should_Pass_When_PagingIsOnBoundaries(int pageNumber, int pageSize)
    {
        validator.TestValidate(new GetRolesListQuery { PageNumber = pageNumber, PageSize = pageSize })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1001)]
    [InlineData(int.MaxValue)]
    public void Should_Fail_When_PageNumberIsOutOfRange(int pageNumber)
    {
        var result = validator.TestValidate(new GetRolesListQuery { PageNumber = pageNumber, PageSize = 5 });

        result.ShouldHaveValidationErrorFor(q => q.PageNumber);
        result.ShouldNotHaveValidationErrorFor(q => q.PageSize);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(1001)]
    public void Should_Fail_When_PageSizeIsOutOfRange(int pageSize)
    {
        var result = validator.TestValidate(new GetRolesListQuery { PageNumber = 1, PageSize = pageSize });

        result.ShouldHaveValidationErrorFor(q => q.PageSize);
        result.ShouldNotHaveValidationErrorFor(q => q.PageNumber);
    }

    [Fact]
    public void Should_Fail_When_PagingIsLeftAtDefaults()
    {
        var result = validator.TestValidate(new GetRolesListQuery());

        result.ShouldHaveValidationErrorFor(q => q.PageNumber);
        result.ShouldHaveValidationErrorFor(q => q.PageSize);
    }
}
