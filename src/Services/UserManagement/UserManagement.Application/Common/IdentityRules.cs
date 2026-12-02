using FluentValidation;

namespace UserManagement.Application.Common;

public static class IdentityRules
{
    // Column length of Identity's UserName, Email and role Name.
    public const int NameMaxLength = 256;

    public static IRuleBuilderOptions<T, string?> ValidIdentityName<T>(this IRuleBuilder<T, string?> rule) =>
        rule
            .NotEmpty()
            .MaximumLength(NameMaxLength);
}
