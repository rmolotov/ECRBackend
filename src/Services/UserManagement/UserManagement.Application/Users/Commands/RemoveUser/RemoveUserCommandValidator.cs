using FluentValidation;
using UserManagement.Application.Common;

namespace UserManagement.Application.Users.Commands.RemoveUser;

public class RemoveUserCommandValidator : AbstractValidator<RemoveUserCommand>
{
    public RemoveUserCommandValidator()
    {
        RuleFor(command => command.UserName)
            .ValidIdentityName();
    }
}
