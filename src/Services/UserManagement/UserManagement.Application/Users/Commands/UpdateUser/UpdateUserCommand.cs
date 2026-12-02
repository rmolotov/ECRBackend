using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Users.Commands.UpdateUser;

public sealed record UpdateUserCommand : IRequest<IdentityResult>
{
    public required string UserName { get; init; }

    public string? Email { get; init; }
}
