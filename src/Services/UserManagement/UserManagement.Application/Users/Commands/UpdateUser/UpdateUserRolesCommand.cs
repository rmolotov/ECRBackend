namespace UserManagement.Application.Users.Commands.UpdateUser;

public record UpdateUserRolesCommand
{
    public required string UserName { get; init; }

    public string[] RolesNames { get; init; }
}