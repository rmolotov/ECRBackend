namespace UserManagement.Application.Roles.UpdateRole;

public record UpdateRoleCommand
{
    public required string CurrentRoleName { get; init; }
    public required string NewRoleName { get; init; }
}