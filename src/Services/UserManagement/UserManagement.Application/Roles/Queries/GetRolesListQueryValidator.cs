using FluentValidation;

namespace UserManagement.Application.Roles.Queries;

public sealed class GetRolesListQueryValidator : AbstractValidator<GetRolesListQuery>
{
    public GetRolesListQueryValidator()
    {
        RuleFor(query => query.PageNumber)
            .InclusiveBetween(1, 1000);

        RuleFor(query => query.PageSize)
            .InclusiveBetween(5, 1000);
    }
}
