using MediatR;
using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Common;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Users.Commands.UpdatePassword;

public class UpdatePasswordCommandHandler(IUserAccountService userAccounts)
    : IRequestHandler<UpdatePasswordCommand, IdentityResult>
{
    public async Task<IdentityResult> Handle(UpdatePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userAccounts.FindByName(request.UserName, cancellationToken);

        return user is null
            ? IdentityResults.NotFound("User", request.UserName)
            : await userAccounts.ChangePassword(user.Id, request.CurrentPassword, request.NewPassword, cancellationToken);
    }
}
