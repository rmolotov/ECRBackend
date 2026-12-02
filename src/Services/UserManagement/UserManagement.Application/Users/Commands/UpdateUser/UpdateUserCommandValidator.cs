using FluentValidation;
using UserManagement.Application.Common;

namespace UserManagement.Application.Users.Commands.UpdateUser;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(command => command.UserName)
            .ValidIdentityName();
        RuleFor(command => command.Email)
            .EmailAddress()
            .MaximumLength(IdentityRules.NameMaxLength)
            .When(command => command.Email is not null);
    }
}
