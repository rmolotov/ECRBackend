using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UserManagement.Application.Common.Behaviors;
using UserManagement.Application.Profiles.Commands.CreatePlayerProfile;
using UserManagement.Application.Users.Queries;
using UserManagement.Tests.Common;

namespace UserManagement.Tests.Commands.Common;

public class ValidatorBehaviorTests
{
    public record Ping(string Value) : IRequest<string>
    {
    }

    private static IValidator<Ping> Validator(params ValidationFailure[] failures)
    {
        var validator = Substitute.For<IValidator<Ping>>();
        validator.ValidateAsync(Arg.Any<IValidationContext>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult(failures));
        return validator;
    }

    [Fact]
    public async Task Should_CallNext_When_ThereAreNoValidators()
    {
        var behavior = new ValidatorBehavior<Ping, string>([]);

        var result = await behavior.Handle(new Ping("x"), _ => Task.FromResult("pong"), CancellationToken.None);

        result.Should().Be("pong");
    }

    [Fact]
    public async Task Should_CallNext_When_AllValidatorsPass()
    {
        var behavior = new ValidatorBehavior<Ping, string>([Validator(), Validator()]);

        var result = await behavior.Handle(new Ping("x"), _ => Task.FromResult("pong"), CancellationToken.None);

        result.Should().Be("pong");
    }

    [Fact]
    public async Task Should_ThrowWithFailuresOfAllValidators_When_SomeValidatorsFail()
    {
        var behavior = new ValidatorBehavior<Ping, string>(
        [
            Validator(new ValidationFailure("Value", "first")),
            Validator(),
            Validator(new ValidationFailure("Value", "second"), new ValidationFailure("Other", "third"))
        ]);
        var nextCalled = false;

        var act = () => behavior.Handle(
            new Ping("x"),
            _ =>
            {
                nextCalled = true;
                return Task.FromResult("pong");
            },
            CancellationToken.None);

        var exception = await act.Should().ThrowAsync<ValidationException>();
        exception.Which.Errors.Select(e => e.ErrorMessage).Should().BeEquivalentTo("first", "second", "third");
        nextCalled.Should().BeFalse();
    }
}

// Validators are picked up from the Application assembly and run before the handlers, void commands included.
public class ValidatorPipelineTests : IDisposable
{
    private readonly SqliteDatabase database = new();
    private readonly ServiceProvider provider;

    public ValidatorPipelineTests()
    {
        provider = TestServices.Create(database);
    }

    public void Dispose()
    {
        provider.Dispose();
        database.Dispose();
    }

    [Fact]
    public async Task Should_ThrowValidationBeforeHandler_When_RequestWithResponseIsInvalid()
    {
        using var scope = provider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        // The handler would throw NotFound for an unknown user; validation must win.
        var act = () => sender.Send(new GetUserByIdQuery { Id = Guid.Empty });

        (await act.Should().ThrowAsync<ValidationException>())
            .Which.Errors.Should().ContainSingle(e => e.PropertyName == nameof(GetUserByIdQuery.Id));
    }

    [Fact]
    public async Task Should_ThrowValidationBeforeHandler_When_VoidCommandIsInvalid()
    {
        using var scope = provider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        var act = () => sender.Send(new CreatePlayerProfileCommand { UserId = Guid.Empty, NickName = "x" });

        (await act.Should().ThrowAsync<ValidationException>())
            .Which.Errors.Select(e => e.PropertyName).Should().BeEquivalentTo(
                nameof(CreatePlayerProfileCommand.UserId),
                nameof(CreatePlayerProfileCommand.NickName));
        await using var context = database.CreateContext();
        (await context.PlayerProfiles.AnyAsync()).Should().BeFalse();
    }
}
