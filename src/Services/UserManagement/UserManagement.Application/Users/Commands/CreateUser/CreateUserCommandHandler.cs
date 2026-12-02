using MediatR;
using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Profiles;
using UserManagement.Application.Profiles.Commands.CreatePlayerProfile;

namespace UserManagement.Application.Users.Commands.CreateUser;

public class CreateUserCommandHandler(
    IUserRepository usersRepository,
    IUserManagementContext dbContext,
    ISender sender) : IRequestHandler<CreateUserCommand, IdentityResult>
{
    public async Task<IdentityResult> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Account and profile are created atomically: a taken nickname rolls the account back.
        await using var transaction = await dbContext.BeginTransaction(cancellationToken);

        try
        {
            var (result, userId) = await usersRepository.Create(
                request.UserName,
                request.Email,
                request.Password,
                cancellationToken);

            if (!result.Succeeded)
            {
                await transaction.Rollback();
                return result;
            }

            await sender.Send(new CreatePlayerProfileCommand
            {
                UserId = userId,
                NickName = request.NickName ?? PlayerProfileRules.GenerateDefaultNickName(userId)
            }, cancellationToken);

            await transaction.Commit(cancellationToken);

            return result;
        }
        catch
        {
            // Without the request token: a cancelled request must still be rolled back.
            await transaction.Rollback();
            throw;
        }
    }
}
