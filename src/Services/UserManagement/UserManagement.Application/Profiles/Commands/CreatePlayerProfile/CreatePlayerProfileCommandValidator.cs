using FluentValidation;

namespace UserManagement.Application.Profiles.Commands.CreatePlayerProfile;

public class CreatePlayerProfileCommandValidator : AbstractValidator<CreatePlayerProfileCommand>
{
    public CreatePlayerProfileCommandValidator()
    {
        RuleFor(command => command.UserId)
            .NotEmpty();
        RuleFor(command => command.NickName)
            .ValidNickName();
    }
}
