using MediatR;
using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Common;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Users.Commands.AddUserRoles;

public class AddUserRolesCommandHandler(IUserAccountService userAccounts)
    : IRequestHandler<AddUserRolesCommand, IdentityResult>
{
    public async Task<IdentityResult> Handle(AddUserRolesCommand request, CancellationToken cancellationToken)
    {
        var user = await userAccounts.FindByName(request.UserName, cancellationToken);

        return user is null
            ? IdentityResults.NotFound("User", request.UserName)
            : await userAccounts.AddToRoles(user.Id, request.RolesNames, cancellationToken);
    }
}
