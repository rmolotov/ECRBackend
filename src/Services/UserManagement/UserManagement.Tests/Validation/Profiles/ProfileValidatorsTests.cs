using FluentValidation.TestHelper;
using UserManagement.Application;
using UserManagement.Application.Profiles.Commands.CreatePlayerProfile;
using UserManagement.Application.Profiles.Commands.UpdatePlayerProfile;
using UserManagement.Application.Profiles.Queries;

namespace UserManagement.Tests.Validation.Profiles;

public class CreatePlayerProfileCommandValidatorTests
{
    private readonly CreatePlayerProfileCommandValidator validator = new();

    [Fact]
    public void Should_Pass_When_CommandIsValid()
    {
        validator.TestValidate(new CreatePlayerProfileCommand { UserId = Guid.NewGuid(), NickName = "Neo" })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_UserIdIsEmpty()
    {
        validator.TestValidate(new CreatePlayerProfileCommand { UserId = Guid.Empty, NickName = "Neo" })
            .ShouldHaveValidationErrorFor(c => c.UserId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ab")]
    [InlineData("Neo Anderson")]
    [InlineData("Neo\n")]
    public void Should_Fail_When_NickNameIsInvalid(string? nickName)
    {
        validator.TestValidate(new CreatePlayerProfileCommand { UserId = Guid.NewGuid(), NickName = nickName! })
            .ShouldHaveValidationErrorFor(c => c.NickName);
    }
}

public class UpdatePlayerProfileCommandValidatorTests
{
    private readonly UpdatePlayerProfileCommandValidator validator = new();

    [Fact]
    public void Should_Pass_When_OnlyUserIdIsSet()
    {
        validator.TestValidate(new UpdatePlayerProfileCommand { UserId = Guid.NewGuid() })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Pass_When_AvatarIsEmptyStringToRemoveIt()
    {
        validator.TestValidate(new UpdatePlayerProfileCommand { UserId = Guid.NewGuid(), AvatarUrl = "" })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_UserIdIsEmpty()
    {
        validator.TestValidate(new UpdatePlayerProfileCommand { UserId = Guid.Empty, NickName = "Neo" })
            .ShouldHaveValidationErrorFor(c => c.UserId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]
    [InlineData("a b c")]
    public void Should_Fail_When_NickNameIsInvalid(string nickName)
    {
        validator.TestValidate(new UpdatePlayerProfileCommand { UserId = Guid.NewGuid(), NickName = nickName })
            .ShouldHaveValidationErrorFor(c => c.NickName);
    }

    [Fact]
    public void Should_Fail_When_AvatarUrlIsTooLong()
    {
        var command = new UpdatePlayerProfileCommand
        {
            UserId = Guid.NewGuid(),
            AvatarUrl = "https://cdn.example.com/" + new string('a', Constants.PlayerProfile.AvatarUrl.MaxLength)
        };

        validator.TestValidate(command).ShouldHaveValidationErrorFor(c => c.AvatarUrl);
    }

    [Theory]
    [InlineData("ftp://x/y")]
    [InlineData("avatar.png")]
    public void Should_Fail_When_AvatarUrlIsNotAbsoluteHttp(string avatarUrl)
    {
        validator.TestValidate(new UpdatePlayerProfileCommand { UserId = Guid.NewGuid(), AvatarUrl = avatarUrl })
            .ShouldHaveValidationErrorFor(c => c.AvatarUrl);
    }
}

public class GetPlayerProfileQueryValidatorTests
{
    private readonly GetPlayerProfileQueryValidator validator = new();

    [Fact]
    public void Should_Pass_When_IdIsSet()
    {
        validator.TestValidate(new GetPlayerProfileQuery { Id = Guid.NewGuid() }).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_IdIsEmpty()
    {
        validator.TestValidate(new GetPlayerProfileQuery { Id = Guid.Empty }).ShouldHaveValidationErrorFor(q => q.Id);
    }
}

public class GetPlayerProfileByNickNameQueryValidatorTests
{
    private readonly GetPlayerProfileByNickNameQueryValidator validator = new();

    [Theory]
    [InlineData("Neo")]
    [InlineData("ab")]
    public void Should_Pass_When_NickNameIsSetAndFitsColumn(string nickName)
    {
        validator.TestValidate(new GetPlayerProfileByNickNameQuery { NickName = nickName }).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Should_Fail_When_NickNameIsEmpty(string? nickName)
    {
        validator.TestValidate(new GetPlayerProfileByNickNameQuery { NickName = nickName! })
            .ShouldHaveValidationErrorFor(q => q.NickName);
    }

    [Fact]
    public void Should_Fail_When_NickNameIsTooLong()
    {
        validator.TestValidate(new GetPlayerProfileByNickNameQuery { NickName = new string('a', Constants.PlayerProfile.NickName.MaxLength + 1) })
            .ShouldHaveValidationErrorFor(q => q.NickName);
    }
}
