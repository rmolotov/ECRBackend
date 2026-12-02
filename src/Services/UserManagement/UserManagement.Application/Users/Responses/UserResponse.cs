namespace UserManagement.Application.Users.Responses;

public sealed record UserResponse
{
    public Guid Id { get; init; }
    
    public string? UserName { get; init; }
    public string? Email { get; init; }
    public bool EmailConfirmed { get; init; }
}
