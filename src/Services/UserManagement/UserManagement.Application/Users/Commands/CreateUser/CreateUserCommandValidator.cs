using FluentValidation;
using UserManagement.Application.Common;
using UserManagement.Application.Profiles;

namespace UserManagement.Application.Users.Commands.CreateUser;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(command => command.UserName)
            .ValidIdentityName();
        RuleFor(command => command.Email)
            .EmailAddress()
            .MaximumLength(IdentityRules.NameMaxLength)
            .When(command => command.Email is not null);
        RuleFor(command => command.Password)
            .NotEmpty();
        RuleFor(command => command.NickName)
            .ValidNickName()
            .When(command => command.NickName is not null);
    }
}
