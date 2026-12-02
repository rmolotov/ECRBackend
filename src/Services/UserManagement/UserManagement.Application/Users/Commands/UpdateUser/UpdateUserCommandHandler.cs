using MediatR;
using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Common;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Users.Commands.UpdateUser;

public class UpdateUserCommandHandler(IUserRepository users)
    : IRequestHandler<UpdateUserCommand, IdentityResult>
{
    public async Task<IdentityResult> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await users.FindByName(request.UserName, cancellationToken);

        return user is null
            ? IdentityResults.NotFound("User", request.UserName)
            : await users.UpdateEmail(user.Id, request.Email, cancellationToken);
    }
}
