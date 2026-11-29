namespace UserManagement.Application.Users.Commands.UpdateUser;

public record UpdateUserCommand
{
    public required string UserName { get; init; }

    public string? Email { get; init; }
}
