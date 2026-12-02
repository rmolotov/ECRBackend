using FluentValidation;
using UserManagement.Application.Common;

namespace UserManagement.Application.Roles.Commands.CreateRole;

public class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleCommandValidator()
    {
        RuleFor(command => command.RoleName)
            .ValidIdentityName();
    }
}
