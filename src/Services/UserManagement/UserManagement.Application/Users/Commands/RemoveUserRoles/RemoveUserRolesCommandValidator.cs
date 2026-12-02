using FluentValidation;
using UserManagement.Application.Common;

namespace UserManagement.Application.Users.Commands.RemoveUserRoles;

public class RemoveUserRolesCommandValidator : AbstractValidator<RemoveUserRolesCommand>
{
    public RemoveUserRolesCommandValidator()
    {
        RuleFor(command => command.UserName)
            .ValidIdentityName();
        RuleFor(command => command.RolesNames)
            .NotEmpty();
        RuleForEach(command => command.RolesNames)
            .ValidIdentityName();
    }
}
