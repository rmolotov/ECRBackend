using FluentValidation;

namespace UserManagement.Application.Users.Commands.RemoveUserById;

public class RemoveUserByIdCommandValidator : AbstractValidator<RemoveUserByIdCommand>
{
    public RemoveUserByIdCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty();
    }
}
