using FluentValidation;
using UserManagement.Application.Common;

namespace UserManagement.Application.Users.Queries;

public class GetUserQueryValidator : AbstractValidator<GetUserQuery>
{
    public GetUserQueryValidator()
    {
        RuleFor(query => query.UserName)
            .ValidIdentityName();
    }
}
