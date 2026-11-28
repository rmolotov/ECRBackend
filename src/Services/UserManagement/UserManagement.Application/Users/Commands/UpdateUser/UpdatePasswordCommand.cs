namespace UserManagement.Application.Users.Commands.UpdateUser;

public record UpdatePasswordCommand
{
    public string UserName { get; init; }

    public string CurrentPassword { get; init; }
    public string NewPassword { get; init; }
}