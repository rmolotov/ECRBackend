using FluentValidation;
using UserManagement.Application.Common;

namespace UserManagement.Application.Users.Commands.UpdatePassword;

public class UpdatePasswordCommandValidator : AbstractValidator<UpdatePasswordCommand>
{
    public UpdatePasswordCommandValidator()
    {
        RuleFor(command => command.UserName)
            .ValidIdentityName();
        RuleFor(command => command.CurrentPassword)
            .NotEmpty();
        RuleFor(command => command.NewPassword)
            .NotEmpty();
    }
}
