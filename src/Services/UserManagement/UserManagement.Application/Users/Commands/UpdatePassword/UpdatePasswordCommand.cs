using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Users.Commands.UpdatePassword;

public sealed record UpdatePasswordCommand : IRequest<IdentityResult>
{
    public required string UserName { get; init; }

    public required string CurrentPassword { get; init; }
    public required string NewPassword { get; init; }
}
