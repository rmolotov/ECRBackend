using MediatR;
using UserManagement.Application.Common.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Users.Responses;

namespace UserManagement.Application.Users.Queries;

public class GetUserByIdQueryHandler(IUserAccountService userAccounts)
    : IRequestHandler<GetUserByIdQuery, UserResponse>
{
    public async Task<UserResponse> Handle(GetUserByIdQuery request, CancellationToken cancellationToken) =>
        await userAccounts.FindById(request.Id, cancellationToken)
        ?? throw new NotFoundException("User", request.Id);
}
