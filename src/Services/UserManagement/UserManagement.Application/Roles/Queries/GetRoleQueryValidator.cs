using FluentValidation;
using UserManagement.Application.Common;

namespace UserManagement.Application.Roles.Queries;

public class GetRoleQueryValidator : AbstractValidator<GetRoleQuery>
{
    public GetRoleQueryValidator()
    {
        RuleFor(query => query.RoleName)
            .ValidIdentityName();
    }
}
