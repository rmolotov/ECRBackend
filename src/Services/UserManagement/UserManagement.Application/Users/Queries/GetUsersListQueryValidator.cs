using FluentValidation;

namespace UserManagement.Application.Users.Queries;

public sealed class GetUsersListQueryValidator : AbstractValidator<GetUsersListQuery>
{
    public GetUsersListQueryValidator()
    {
        RuleFor(query => query.PageNumber)
            .InclusiveBetween(1, 1000);

        RuleFor(query => query.PageSize)
            .InclusiveBetween(5, 1000);
    }
}
