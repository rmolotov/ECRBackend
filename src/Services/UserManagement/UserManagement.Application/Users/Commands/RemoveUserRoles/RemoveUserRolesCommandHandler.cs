using MediatR;
using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Common;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Users.Commands.RemoveUserRoles;

public class RemoveUserRolesCommandHandler(IUserAccountService userAccounts)
    : IRequestHandler<RemoveUserRolesCommand, IdentityResult>
{
    public async Task<IdentityResult> Handle(RemoveUserRolesCommand request, CancellationToken cancellationToken)
    {
        var user = await userAccounts.FindByName(request.UserName, cancellationToken);

        return user is null
            ? IdentityResults.NotFound("User", request.UserName)
            : await userAccounts.RemoveFromRoles(user.Id, request.RolesNames, cancellationToken);
    }
}
