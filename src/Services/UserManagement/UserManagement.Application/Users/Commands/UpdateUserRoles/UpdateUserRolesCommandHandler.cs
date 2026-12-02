using MediatR;
using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Common;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Users.Commands.UpdateUserRoles;

public class UpdateUserRolesCommandHandler(
    IUserRepository usersRepository,
    IUserManagementContext dbContext) : IRequestHandler<UpdateUserRolesCommand, IdentityResult>
{
    public async Task<IdentityResult> Handle(UpdateUserRolesCommand request, CancellationToken cancellationToken)
    {
        var user = await usersRepository.FindByName(request.UserName, cancellationToken);
        if (user is null)
            return IdentityResults.NotFound("User", request.UserName);

        // Adding and removing are applied together or not at all.
        await using var transaction = await dbContext.BeginTransaction(cancellationToken);

        try
        {
            if (request.RolesToAdd is not null)
            {
                var result = await usersRepository.AddToRoles(user.Id, request.RolesToAdd, cancellationToken);
                if (!result.Succeeded)
                {
                    await transaction.Rollback();
                    return result;
                }
            }

            if (request.RolesToRemove is not null)
            {
                var result = await usersRepository.RemoveFromRoles(user.Id, request.RolesToRemove, cancellationToken);
                if (!result.Succeeded)
                {
                    await transaction.Rollback();
                    return result;
                }
            }

            await transaction.Commit(cancellationToken);

            return IdentityResult.Success;
        }
        catch
        {
            // Without the request token: a cancelled request must still be rolled back.
            await transaction.Rollback();
            throw;
        }
    }
}
