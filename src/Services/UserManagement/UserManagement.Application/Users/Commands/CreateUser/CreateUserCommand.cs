namespace UserManagement.Application.Users.Commands.CreateUser;

public record CreateUserCommand
{
    public required string UserName { get; init; }
    public required string Password { get; init; }

    public string? Email { get; init; }
    public string? NickName { get; init; }
}
