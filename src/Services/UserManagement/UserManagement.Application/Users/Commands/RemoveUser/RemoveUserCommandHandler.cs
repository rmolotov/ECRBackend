using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Application.Exceptions;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Users.Commands.RemoveUser;

public class RemoveUserCommandHandler(IUserRepository usersRepository)
    : IRequestHandler<RemoveUserCommand, IdentityResult>
{
    public async Task<IdentityResult> Handle(RemoveUserCommand request, CancellationToken cancellationToken)
    {
        var user = await usersRepository.FindById(request.Id, cancellationToken);
        if (user is null)
            throw new NotFoundException("User", request.Id);

        return await usersRepository.Delete(user.Id, cancellationToken);
    }
}
