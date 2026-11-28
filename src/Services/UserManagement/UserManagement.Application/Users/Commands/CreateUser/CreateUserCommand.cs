namespace UserManagement.Application.Users.Commands.CreateUser;

public record CreateUserCommand
{
    public string UserName { get; init; }
    public string? Email { get; init; }
    public string Password { get; init; }

    // Defaults to a generated "Player..." nickname.
    public string? NickName { get; init; }
}
