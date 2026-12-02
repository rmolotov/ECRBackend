using MediatR;
using UserManagement.Application.Common.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Users.Responses;

namespace UserManagement.Application.Users.Queries;

public class GetUserQueryHandler(IUserAccountService userAccounts) : IRequestHandler<GetUserQuery, UserResponse>
{
    public async Task<UserResponse> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var userName = request.UserName!;

        return await userAccounts.FindByName(userName, cancellationToken)
               ?? throw new NotFoundException("User", userName);
    }
}
