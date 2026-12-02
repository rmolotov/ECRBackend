using FluentValidation.TestHelper;
using UserManagement.Application.Common;
using UserManagement.Application.Users.Queries;

namespace UserManagement.Tests.Validation.Users;

public class GetUserQueryValidatorTests
{
    private readonly GetUserQueryValidator validator = new();

    [Fact]
    public void Should_Pass_When_UserNameIsSet()
    {
        validator.TestValidate(new GetUserQuery { UserName = "neo" }).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Should_Fail_When_UserNameIsEmpty(string? userName)
    {
        validator.TestValidate(new GetUserQuery { UserName = userName }).ShouldHaveValidationErrorFor(q => q.UserName);
    }

    [Fact]
    public void Should_Fail_When_UserNameIsTooLong()
    {
        validator.TestValidate(new GetUserQuery { UserName = new string('a', IdentityRules.NameMaxLength + 1) })
            .ShouldHaveValidationErrorFor(q => q.UserName);
    }
}

public class GetUserByIdQueryValidatorTests
{
    private readonly GetUserByIdQueryValidator validator = new();

    [Fact]
    public void Should_Pass_When_IdIsSet()
    {
        validator.TestValidate(new GetUserByIdQuery { Id = Guid.NewGuid() }).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_IdIsEmpty()
    {
        validator.TestValidate(new GetUserByIdQuery { Id = Guid.Empty }).ShouldHaveValidationErrorFor(q => q.Id);
    }
}

public class GetUsersListQueryValidatorTests
{
    private readonly GetUsersListQueryValidator validator = new();

    [Theory]
    [InlineData(1, 5)]
    [InlineData(1, 1000)]
    [InlineData(1000, 5)]
    [InlineData(1000, 1000)]
    public void Should_Pass_When_PagingIsOnBoundaries(int pageNumber, int pageSize)
    {
        validator.TestValidate(new GetUsersListQuery { PageNumber = pageNumber, PageSize = pageSize })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1001)]
    [InlineData(int.MaxValue)]
    public void Should_Fail_When_PageNumberIsOutOfRange(int pageNumber)
    {
        var result = validator.TestValidate(new GetUsersListQuery { PageNumber = pageNumber, PageSize = 5 });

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
        var result = validator.TestValidate(new GetUsersListQuery { PageNumber = 1, PageSize = pageSize });

        result.ShouldHaveValidationErrorFor(q => q.PageSize);
        result.ShouldNotHaveValidationErrorFor(q => q.PageNumber);
    }

    [Fact]
    public void Should_Fail_When_PagingIsLeftAtDefaults()
    {
        var result = validator.TestValidate(new GetUsersListQuery());

        result.ShouldHaveValidationErrorFor(q => q.PageNumber);
        result.ShouldHaveValidationErrorFor(q => q.PageSize);
    }
}
