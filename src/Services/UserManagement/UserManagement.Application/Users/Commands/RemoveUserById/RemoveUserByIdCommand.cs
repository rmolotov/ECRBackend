using MediatR;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Users.Commands.RemoveUserById;

public record RemoveUserByIdCommand(Guid Id) : IRequest<IdentityResult>
{
}