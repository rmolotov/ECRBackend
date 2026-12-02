using MediatR;
using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Common;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Users.Commands.RemoveUser;

public class RemoveUserCommandHandler(IUserAccountService userAccounts)
    : IRequestHandler<RemoveUserCommand, IdentityResult>
{
    public async Task<IdentityResult> Handle(RemoveUserCommand request, CancellationToken cancellationToken)
    {
        var userName = request.UserName!;
        var user = await userAccounts.FindByName(userName, cancellationToken);

        return user is null
            ? IdentityResults.NotFound("User", userName)
            : await userAccounts.Delete(user.Id, cancellationToken);
    }
}
