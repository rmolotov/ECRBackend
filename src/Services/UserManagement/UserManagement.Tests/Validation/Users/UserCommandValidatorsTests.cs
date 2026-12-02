using FluentValidation.TestHelper;
using UserManagement.Application.Common;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Users.Commands.CreateUser;
using UserManagement.Application.Users.Commands.RemoveUser;
using UserManagement.Application.Users.Commands.UpdatePassword;
using UserManagement.Application.Users.Commands.UpdateUser;
using UserManagement.Application.Users.Commands.UpdateUserRoles;

namespace UserManagement.Tests.Validation.Users;

public class CreateUserCommandValidatorTests
{
    private readonly CreateUserCommandValidator validator = new();

    private static CreateUserCommand Valid() => new()
    {
        UserName = "neo",
        Email = "neo@example.com",
        Password = "P@ssw0rd",
        NickName = "Neo"
    };

    [Fact]
    public void Should_Pass_When_CommandIsValid()
    {
        validator.TestValidate(Valid()).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Pass_When_OptionalEmailAndNickNameAreNull()
    {
        var command = Valid() with { Email = null, NickName = null };

        validator.TestValidate(command).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Should_Fail_When_UserNameIsEmpty(string? userName)
    {
        var command = Valid() with { UserName = userName! };

        validator.TestValidate(command).ShouldHaveValidationErrorFor(c => c.UserName);
    }

    [Fact]
    public void Should_Fail_When_UserNameIsTooLong()
    {
        var command = Valid() with { UserName = new string('a', IdentityRules.NameMaxLength + 1) };

        validator.TestValidate(command).ShouldHaveValidationErrorFor(c => c.UserName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void Should_Fail_When_EmailIsInvalid(string email)
    {
        var command = Valid() with { Email = email };

        validator.TestValidate(command).ShouldHaveValidationErrorFor(c => c.Email);
    }

    [Fact]
    public void Should_Fail_When_EmailIsTooLong()
    {
        var command = Valid() with { Email = new string('a', IdentityRules.NameMaxLength) + "@example.com" };

        validator.TestValidate(command).ShouldHaveValidationErrorFor(c => c.Email);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Should_Fail_When_PasswordIsEmpty(string? password)
    {
        var command = Valid() with { Password = password! };

        validator.TestValidate(command).ShouldHaveValidationErrorFor(c => c.Password);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]
    [InlineData("Neo Anderson")]
    [InlineData("abcdefghijklmnopq")]
    public void Should_Fail_When_NickNameIsInvalid(string nickName)
    {
        var command = Valid() with { NickName = nickName };

        validator.TestValidate(command).ShouldHaveValidationErrorFor(c => c.NickName);
    }
}

public class UpdateUserCommandValidatorTests
{
    private readonly UpdateUserCommandValidator validator = new();

    [Theory]
    [InlineData("neo@example.com")]
    [InlineData(null)]
    public void Should_Pass_When_CommandIsValid(string? email)
    {
        validator.TestValidate(new UpdateUserCommand { UserName = "neo", Email = email })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_UserNameIsEmpty()
    {
        validator.TestValidate(new UpdateUserCommand { UserName = "" })
            .ShouldHaveValidationErrorFor(c => c.UserName);
    }

    [Fact]
    public void Should_Fail_When_EmailIsInvalid()
    {
        validator.TestValidate(new UpdateUserCommand { UserName = "neo", Email = "neo" })
            .ShouldHaveValidationErrorFor(c => c.Email);
    }
}

public class UpdatePasswordCommandValidatorTests
{
    private readonly UpdatePasswordCommandValidator validator = new();

    private static UpdatePasswordCommand Valid() => new()
    {
        UserName = "neo",
        CurrentPassword = "old",
        NewPassword = "new"
    };

    [Fact]
    public void Should_Pass_When_CommandIsValid()
    {
        validator.TestValidate(Valid()).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_UserNameIsEmpty()
    {
        validator.TestValidate(Valid() with { UserName = "" }).ShouldHaveValidationErrorFor(c => c.UserName);
    }

    [Fact]
    public void Should_Fail_When_CurrentPasswordIsEmpty()
    {
        validator.TestValidate(Valid() with { CurrentPassword = "" })
            .ShouldHaveValidationErrorFor(c => c.CurrentPassword);
    }

    [Fact]
    public void Should_Fail_When_NewPasswordIsEmpty()
    {
        validator.TestValidate(Valid() with { NewPassword = "" })
            .ShouldHaveValidationErrorFor(c => c.NewPassword);
    }
}

public class RemoveUserCommandValidatorTests
{
    private readonly RemoveUserCommandValidator validator = new();

    [Fact]
    public void Should_Pass_When_IdIsSet()
    {
        validator.TestValidate(new RemoveUserCommand { Id = Guid.NewGuid() }).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_IdIsEmpty()
    {
        validator.TestValidate(new RemoveUserCommand { Id = Guid.Empty }).ShouldHaveValidationErrorFor(c => c.Id);
    }
}

public class UpdateUserRolesCommandValidatorTests
{
    private readonly IRoleRepository roles = Substitute.For<IRoleRepository>();
    private readonly UpdateUserRolesCommandValidator validator;

    public UpdateUserRolesCommandValidatorTests()
    {
        roles.FindMissing(default!, default).ReturnsForAnyArgs(Array.Empty<string>());
        validator = new UpdateUserRolesCommandValidator(roles);
    }

    [Fact]
    public async Task Should_Pass_When_BothListsAreDisjoint()
    {
        var command = new UpdateUserRolesCommand
        {
            UserName = "neo",
            RolesToAdd = ["Admin", "Player"],
            RolesToRemove = ["Guest"]
        };

        var result = await validator.TestValidateAsync(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Should_Pass_When_OnlyRolesToAddAreSet()
    {
        var result = await validator.TestValidateAsync(new UpdateUserRolesCommand { UserName = "neo", RolesToAdd = ["Admin"] });

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Should_Pass_When_OnlyRolesToRemoveAreSet()
    {
        var result = await validator.TestValidateAsync(new UpdateUserRolesCommand { UserName = "neo", RolesToRemove = ["Admin"] });

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Should_Fail_When_NeitherListIsSet()
    {
        var result = await validator.TestValidateAsync(new UpdateUserRolesCommand { UserName = "neo" });

        result.Errors.Should().ContainSingle()
            .Which.ErrorMessage.Should().Be("RolesToAdd or RolesToRemove must be specified");
    }

    [Fact]
    public async Task Should_Fail_When_ListsIntersectInDifferentCase()
    {
        var command = new UpdateUserRolesCommand
        {
            UserName = "neo",
            RolesToAdd = ["Admin", "Player"],
            RolesToRemove = ["ADMIN"]
        };

        var result = await validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(c => c.RolesToRemove)
            .WithErrorMessage("RolesToAdd and RolesToRemove must not intersect");
    }

    [Fact]
    public async Task Should_Fail_When_UserNameIsEmpty()
    {
        var result = await validator.TestValidateAsync(new UpdateUserRolesCommand { UserName = "", RolesToAdd = ["Admin"] });

        result.ShouldHaveValidationErrorFor(c => c.UserName);
    }

    [Fact]
    public async Task Should_Fail_When_SomeRoleToAddIsEmpty()
    {
        var result = await validator.TestValidateAsync(new UpdateUserRolesCommand { UserName = "neo", RolesToAdd = ["Admin", ""] });

        result.ShouldHaveValidationErrorFor("RolesToAdd[1]");
    }

    [Fact]
    public async Task Should_Fail_When_SomeRoleToRemoveIsTooLong()
    {
        var command = new UpdateUserRolesCommand
        {
            UserName = "neo",
            RolesToRemove = [new string('r', IdentityRules.NameMaxLength + 1)]
        };

        var result = await validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor("RolesToRemove[0]");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Should_FailWithoutLookup_When_RoleListIsEmpty(bool rolesToAdd)
    {
        var command = Command(rolesToAdd, []);

        var result = await validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(Property(rolesToAdd));
        await roles.DidNotReceiveWithAnyArgs().FindMissing(default!, default);
    }

    [Theory]
    [InlineData(true, "RolesToAdd must be unique")]
    [InlineData(false, "RolesToRemove must be unique")]
    public async Task Should_FailWithoutLookup_When_RolesRepeatInDifferentCase(bool rolesToAdd, string message)
    {
        var command = Command(rolesToAdd, ["Admin", "admin"]);

        var result = await validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(Property(rolesToAdd))
            .WithErrorMessage(message);
        await roles.DidNotReceiveWithAnyArgs().FindMissing(default!, default);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Should_SkipLookup_When_ListHasInvalidName(bool rolesToAdd)
    {
        var command = Command(rolesToAdd, ["Admin", ""]);

        var result = await validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor($"{Property(rolesToAdd)}[1]");
        result.Errors.Should().NotContain(error => error.ErrorMessage.Contains("do not exist"));
        await roles.DidNotReceiveWithAnyArgs().FindMissing(default!, default);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Should_FailWithMissingNames_When_RolesDoNotExist(bool rolesToAdd)
    {
        roles.FindMissing(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>())
            .Returns(["Ghost", "Phantom"]);
        var command = Command(rolesToAdd, ["Admin", "Ghost", "Phantom"]);

        var result = await validator.TestValidateAsync(command);

        result.Errors.Should().ContainSingle()
            .Which.ErrorMessage.Should().Be("Roles Ghost, Phantom do not exist");
        await roles.Received(1).FindMissing(
            Arg.Is<IReadOnlyCollection<string>>(names => names.SequenceEqual(new[] { "Admin", "Ghost", "Phantom" })),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_LookUpEachList_When_BothListsAreSet()
    {
        var command = new UpdateUserRolesCommand
        {
            UserName = "neo",
            RolesToAdd = ["Admin"],
            RolesToRemove = ["Guest"]
        };

        await validator.TestValidateAsync(command);

        await roles.Received(1).FindMissing(
            Arg.Is<IReadOnlyCollection<string>>(names => names.SequenceEqual(new[] { "Admin" })),
            Arg.Any<CancellationToken>());
        await roles.Received(1).FindMissing(
            Arg.Is<IReadOnlyCollection<string>>(names => names.SequenceEqual(new[] { "Guest" })),
            Arg.Any<CancellationToken>());
    }

    private static UpdateUserRolesCommand Command(bool rolesToAdd, string[] roleNames)
    {
        return rolesToAdd
            ? new UpdateUserRolesCommand { UserName = "neo", RolesToAdd = roleNames }
            : new UpdateUserRolesCommand { UserName = "neo", RolesToRemove = roleNames };
    }

    private static string Property(bool rolesToAdd)
    {
        return rolesToAdd ? nameof(UpdateUserRolesCommand.RolesToAdd) : nameof(UpdateUserRolesCommand.RolesToRemove);
    }
}
