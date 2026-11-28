using FluentValidation;

namespace UserManagement.Application.Profiles.Commands.UpdatePlayerProfile;

public class UpdatePlayerProfileCommandValidator : AbstractValidator<UpdatePlayerProfileCommand>
{
    public UpdatePlayerProfileCommandValidator()
    {
        RuleFor(command => command.UserId)
            .NotEmpty();
        RuleFor(command => command.NickName)
            .ValidNickName()
            .When(command => command.NickName is not null);
        RuleFor(command => command.AvatarUrl)
            .ValidAvatarUrl();
    }
}
