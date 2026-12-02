using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Users.Commands.CreateUser;

public sealed record CreateUserCommand : IRequest<IdentityResult>
{
    public required string UserName { get; init; }
    public required string Password { get; init; }

    public string? Email { get; init; }
    public string? NickName { get; init; }
}
