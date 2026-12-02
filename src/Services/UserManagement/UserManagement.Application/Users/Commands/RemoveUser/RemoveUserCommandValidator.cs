using FluentValidation;

namespace UserManagement.Application.Users.Commands.RemoveUser;

public class RemoveUserCommandValidator : AbstractValidator<RemoveUserCommand>
{
    public RemoveUserCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty();
    }
}
