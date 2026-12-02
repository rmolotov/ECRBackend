using MediatR;
using Shared.Application.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Users.Responses;

namespace UserManagement.Application.Users.Queries;

public class GetUserQueryHandler(IUserRepository users) : IRequestHandler<GetUserQuery, UserResponse>
{
    public async Task<UserResponse> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var userName = request.UserName!;

        return await users.FindByName(userName, cancellationToken)
               ?? throw new NotFoundException("User", userName);
    }
}
