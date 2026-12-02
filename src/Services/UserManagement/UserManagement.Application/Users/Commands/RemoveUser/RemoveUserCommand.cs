using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Users.Commands.RemoveUser;

public sealed record RemoveUserCommand : IRequest<IdentityResult>
{
    public Guid Id { get; init; }
}
