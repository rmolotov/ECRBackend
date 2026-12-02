using MediatR;
using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Common.Exceptions;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Users.Commands.RemoveUserById;

public class RemoveUserByIdCommandHandler(IUserAccountService userAccounts)
    : IRequestHandler<RemoveUserByIdCommand, IdentityResult>
{
    public async Task<IdentityResult> Handle(RemoveUserByIdCommand request, CancellationToken cancellationToken)
    {
        var user = await userAccounts.FindById(request.Id, cancellationToken);
        if (user is null)
            throw new NotFoundException("User", request.Id);

        return await userAccounts.Delete(user.Id, cancellationToken);
    }
}
