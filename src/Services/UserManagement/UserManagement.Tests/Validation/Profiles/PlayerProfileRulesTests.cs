using FluentValidation;
using UserManagement.Application;
using Shared.Application.Exceptions;
using UserManagement.Application.Profiles;
using UserManagement.Persistence.Database;
using UserManagement.Tests.Common;

namespace UserManagement.Tests.Validation.Profiles;

public class PlayerProfileRulesTests
{
    [Fact]
    public void Should_GeneratePlayerPrefixWithFirstIdDigits_When_DefaultNickNameIsRequested()
    {
        var nickName = PlayerProfileRules.GenerateDefaultNickName(Guid.Parse("0f8fad5b-d9cb-469f-a165-70867728950e"));

        nickName.Should().Be("Player0f8fad5b");
    }

    [Fact]
    public void Should_GenerateValidNickNameDifferentPerUser_When_DefaultNickNameIsRequested()
    {
        var first = PlayerProfileRules.GenerateDefaultNickName(Guid.NewGuid());
        var second = PlayerProfileRules.GenerateDefaultNickName(Guid.NewGuid());

        IsValidNickName(first).Should().BeTrue();
        IsValidNickName(second).Should().BeTrue();
        first.Should().NotBe(second);
    }

    [Theory]
    [InlineData("Neo", "neo")]
    [InlineData("NEO", "neo")]
    [InlineData("The_One-99", "the_one-99")]
    public void Should_LowerCaseNickName_When_Normalized(string nickName, string expected)
    {
        PlayerProfileRules.NormalizeNickName(nickName).Should().Be(expected);
    }

    [Theory]
    [InlineData("Neo")]
    [InlineData("Player_123")]
    [InlineData("the-one")]
    [InlineData("abcdefghijklmnop")]
    public void Should_AcceptNickName_When_ItHasValidLengthAndOnlyAllowedCharacters(string nickName)
    {
        IsValidNickName(nickName).Should().BeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("ab")]
    [InlineData("abcdefghijklmnopq")]
    [InlineData("Neo Anderson")]
    [InlineData(" Neo")]
    [InlineData("Neo\t")]
    [InlineData("Neo\n")]
    [InlineData("Нео")]
    [InlineData("Neo!")]
    [InlineData("Neo.One")]
    public void Should_RejectNickName_When_ItHasInvalidLengthOrCharacters(string? nickName)
    {
        IsValidNickName(nickName).Should().BeFalse();
    }

    [Fact]
    public void Should_UseConstantsAsBounds_When_CheckingNickNameLength()
    {
        IsValidNickName(new string('a', Constants.PlayerProfile.NickName.MinLength)).Should().BeTrue();
        IsValidNickName(new string('a', Constants.PlayerProfile.NickName.MaxLength)).Should().BeTrue();
        IsValidNickName(new string('a', Constants.PlayerProfile.NickName.MinLength - 1)).Should().BeFalse();
        IsValidNickName(new string('a', Constants.PlayerProfile.NickName.MaxLength + 1)).Should().BeFalse();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("https://cdn.example.com/avatar.png")]
    [InlineData("http://cdn.example.com/avatar.png")]
    public void Should_AcceptAvatarUrl_When_ItIsEmptyOrAbsoluteHttp(string? avatarUrl)
    {
        IsValidAvatarUrl(avatarUrl).Should().BeTrue();
    }

    [Theory]
    [InlineData("  ")]
    [InlineData("avatar.png")]
    [InlineData("/avatars/1.png")]
    [InlineData("ftp://cdn.example.com/avatar.png")]
    [InlineData("javascript:alert(1)")]
    [InlineData("file:///etc/passwd")]
    public void Should_RejectAvatarUrl_When_ItIsNotAbsoluteHttp(string avatarUrl)
    {
        IsValidAvatarUrl(avatarUrl).Should().BeFalse();
    }

    [Fact]
    public void Should_RespectMaxLength_When_CheckingAvatarUrl()
    {
        const string prefix = "https://cdn.example.com/";
        var longest = prefix + new string('a', Constants.PlayerProfile.AvatarUrl.MaxLength - prefix.Length);

        IsValidAvatarUrl(longest).Should().BeTrue();
        IsValidAvatarUrl(longest + "a").Should().BeFalse();
    }

    // The checks are private: they are exercised through the public FluentValidation rules.
    private static bool IsValidNickName(string? nickName) =>
        new NickNameValidator().Validate(new Value { Text = nickName }).IsValid;

    private static bool IsValidAvatarUrl(string? avatarUrl) =>
        new AvatarUrlValidator().Validate(new Value { Text = avatarUrl }).IsValid;

    private record Value
    {
        public string? Text { get; init; }
    }

    private class NickNameValidator : AbstractValidator<Value>
    {
        public NickNameValidator()
        {
            RuleFor(value => value.Text).ValidNickName();
        }
    }

    private class AvatarUrlValidator : AbstractValidator<Value>
    {
        public AvatarUrlValidator()
        {
            RuleFor(value => value.Text).ValidAvatarUrl();
        }
    }
}

public class EnsureNickNameIsFreeTests : IDisposable
{
    private readonly SqliteDatabase database = new();
    private readonly UserManagementContext context;

    public EnsureNickNameIsFreeTests()
    {
        context = database.CreateContext();
    }

    public void Dispose()
    {
        context.Dispose();
        database.Dispose();
    }

    [Fact]
    public async Task Should_Pass_When_NickNameIsNotUsed()
    {
        await context.AddPlayer("Neo");

        var act = () => context.EnsureNickNameIsFree("Trinity", Guid.NewGuid(), CancellationToken.None);

        await act.Should().NotThrowAsync();
    }

    [Theory]
    [InlineData("Neo")]
    [InlineData("neo")]
    [InlineData("NEO")]
    public async Task Should_ThrowConflict_When_AnotherPlayerHasNickNameInAnyCase(string nickName)
    {
        await context.AddPlayer("Neo");

        var act = () => context.EnsureNickNameIsFree(nickName, Guid.NewGuid(), CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>().WithMessage($"*{nickName}*taken*");
    }

    [Fact]
    public async Task Should_Pass_When_NickNameBelongsToOwner()
    {
        var owner = await context.AddPlayer("Neo");

        var act = () => context.EnsureNickNameIsFree("NEO", owner.Id, CancellationToken.None);

        await act.Should().NotThrowAsync();
    }
}
