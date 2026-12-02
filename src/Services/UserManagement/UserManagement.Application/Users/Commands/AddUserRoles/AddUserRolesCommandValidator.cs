using FluentValidation;
using UserManagement.Application.Common;

namespace UserManagement.Application.Users.Commands.AddUserRoles;

public class AddUserRolesCommandValidator : AbstractValidator<AddUserRolesCommand>
{
    public AddUserRolesCommandValidator()
    {
        RuleFor(command => command.UserName)
            .ValidIdentityName();
        RuleFor(command => command.RolesNames)
            .NotEmpty();
        RuleForEach(command => command.RolesNames)
            .ValidIdentityName();
    }
}
