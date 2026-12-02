using MediatR;
using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Common;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Users.Commands.UpdatePassword;

public class UpdatePasswordCommandHandler(IUserRepository users)
    : IRequestHandler<UpdatePasswordCommand, IdentityResult>
{
    public async Task<IdentityResult> Handle(UpdatePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await users.FindByName(request.UserName, cancellationToken);

        return user is null
            ? IdentityResults.NotFound("User", request.UserName)
            : await users.ChangePassword(user.Id, request.CurrentPassword, request.NewPassword, cancellationToken);
    }
}
