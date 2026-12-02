using FluentValidation;
using UserManagement.Application.Common;

namespace UserManagement.Application.Roles.Commands.RemoveRole;

public class RemoveRoleCommandValidator : AbstractValidator<RemoveRoleCommand>
{
    public RemoveRoleCommandValidator()
    {
        RuleFor(command => command.RoleName)
            .ValidIdentityName();
    }
}
