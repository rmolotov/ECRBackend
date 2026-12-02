using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Application.Exceptions;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Users.Commands.UpdateUser;

public class UpdateUserCommandHandler(IUserRepository users)
    : IRequestHandler<UpdateUserCommand, IdentityResult>
{
    public async Task<IdentityResult> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await users.FindByName(request.UserName, cancellationToken);

        if (user is null)
            throw new NotFoundException("User", request.UserName);

        return await users.UpdateEmail(user.Id, request.Email, cancellationToken);
    }
}
