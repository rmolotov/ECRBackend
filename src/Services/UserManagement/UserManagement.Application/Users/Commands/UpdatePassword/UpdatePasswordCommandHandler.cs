using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Application.Exceptions;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Users.Commands.UpdatePassword;

public class UpdatePasswordCommandHandler(IUserRepository users)
    : IRequestHandler<UpdatePasswordCommand, IdentityResult>
{
    public async Task<IdentityResult> Handle(UpdatePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await users.FindByName(request.UserName, cancellationToken);

        if (user is null)
            throw new NotFoundException("User", request.UserName);

        return await users.ChangePassword(user.Id, request.CurrentPassword, request.NewPassword, cancellationToken);
    }
}
