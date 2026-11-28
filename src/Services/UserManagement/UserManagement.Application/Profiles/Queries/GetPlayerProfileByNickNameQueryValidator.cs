using FluentValidation;
namespace UserManagement.Application.Profiles.Queries;

public class GetPlayerProfileByNickNameQueryValidator : AbstractValidator<GetPlayerProfileByNickNameQuery>
{
    public GetPlayerProfileByNickNameQueryValidator()
    {
        RuleFor(query => query.NickName)
            .NotEmpty()
            .MaximumLength(Constants.PlayerProfile.NickName.MaxLength);
    }
}
