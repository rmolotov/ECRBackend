using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Users.Commands.RemoveUser;

public record RemoveUserCommand(string? UserName) : IRequest<IdentityResult>
{
}