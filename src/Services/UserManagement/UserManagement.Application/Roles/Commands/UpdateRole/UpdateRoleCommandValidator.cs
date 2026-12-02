using FluentValidation;
using UserManagement.Application.Common;

namespace UserManagement.Application.Roles.Commands.UpdateRole;

public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleCommandValidator()
    {
        RuleFor(command => command.CurrentRoleName)
            .ValidIdentityName();
        RuleFor(command => command.NewRoleName)
            .ValidIdentityName();
    }
}
