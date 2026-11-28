namespace UserManagement.Application.Roles.UpdateRole;

public record UpdateRoleCommand
{
    public string currentRoleName { get; init; }
    public string NewRoleName { get; init; }
}