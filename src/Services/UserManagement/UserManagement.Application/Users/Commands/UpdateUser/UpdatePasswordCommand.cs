namespace UserManagement.Application.Users.Commands.UpdateUser;

public record UpdatePasswordCommand
{
    public required string UserName { get; init; }

    public required string CurrentPassword { get; init; }
    public required string NewPassword { get; init; }
}