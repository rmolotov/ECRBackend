using FluentValidation;
using UserManagement.Application.Common;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Users.Commands.UpdateUserRoles;

public sealed class UpdateUserRolesCommandValidator : AbstractValidator<UpdateUserRolesCommand>
{
    public UpdateUserRolesCommandValidator(IRoleRepository roles)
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

        RuleFor(command => command.RolesToAdd!)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(BeUnique)
            .WithMessage(string.Format("{0} must be unique", nameof(UpdateUserRolesCommand.RolesToAdd)))
            .CustomAsync((roleNames, context, cancellationToken) =>
                EnsureRolesExist(roles, roleNames, context, cancellationToken))
            .When(command => command.RolesToAdd is not null);

        RuleFor(command => command.RolesToRemove!)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(BeUnique)
            .WithMessage(string.Format("{0} must be unique", nameof(UpdateUserRolesCommand.RolesToRemove)))
            .CustomAsync((roleNames, context, cancellationToken) =>
                EnsureRolesExist(roles, roleNames, context, cancellationToken))
            .When(command => command.RolesToRemove is not null);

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

    private static bool BeUnique(string[] roleNames)
    {
        return roleNames
            .Select(roleName => roleName.ToLowerInvariant())
            .Distinct()
            .Count() == roleNames.Length;
    }

    private static async Task EnsureRolesExist(
        IRoleRepository roles,
        string[] roleNames,
        ValidationContext<UpdateUserRolesCommand> context,
        CancellationToken cancellationToken)
    {
        // Invalid names are already reported per element; looking them up would only add noise.
        if (roleNames.Any(roleName => string.IsNullOrEmpty(roleName) || roleName.Length > IdentityRules.NameMaxLength))
            return;

        var missing = await roles.FindMissing(roleNames, cancellationToken);
        if (missing.Count > 0)
            context.AddFailure(string.Format("Roles {0} do not exist", string.Join(", ", missing)));
    }
}
