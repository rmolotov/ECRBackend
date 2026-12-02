using FluentValidation;
using UserManagement.Application.Common;

namespace UserManagement.Application.Users.Commands.UpdateUserRoles;

public sealed class UpdateUserRolesCommandValidator : AbstractValidator<UpdateUserRolesCommand>
{
    public UpdateUserRolesCommandValidator()
    {
        RuleFor(command => command.UserName)
            .ValidIdentityName();

        RuleFor(command => command)
            .Must(command => command.RolesToAdd is not null || command.RolesToRemove is not null)
            .WithMessage(string.Format("{0} or {1} must be specified",
                nameof(UpdateUserRolesCommand.RolesToAdd),
                nameof(UpdateUserRolesCommand.RolesToRemove)));

        RuleForEach(command => command.RolesToAdd)
            .ValidIdentityName();

        RuleForEach(command => command.RolesToRemove)
            .ValidIdentityName();

        // Identity compares role names case-insensitively (normalized names).
        RuleFor(command => command.RolesToRemove)
            .Must((command, rolesToRemove) => !command.RolesToAdd!
                .Intersect(rolesToRemove!, StringComparer.OrdinalIgnoreCase)
                .Any())
            .WithMessage(string.Format("{0} and {1} must not intersect",
                nameof(UpdateUserRolesCommand.RolesToAdd),
                nameof(UpdateUserRolesCommand.RolesToRemove)))
            .When(command => command.RolesToAdd is not null && command.RolesToRemove is not null);
    }
}
