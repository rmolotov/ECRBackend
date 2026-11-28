using FluentValidation;

namespace UserManagement.Application.Profiles.Queries;

public class GetPlayerProfileQueryValidator : AbstractValidator<GetPlayerProfileQuery>
{
    public GetPlayerProfileQueryValidator()
    {
        RuleFor(query => query.Id)
            .NotEmpty();
    }
}
