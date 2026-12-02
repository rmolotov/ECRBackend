using MediatR;
using Shared.Application.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Users.Responses;

namespace UserManagement.Application.Users.Queries;

public class GetUserByIdQueryHandler(IUserRepository users) 
    : IRequestHandler<GetUserByIdQuery, UserResponse>
{
    public async Task<UserResponse> Handle(GetUserByIdQuery request, CancellationToken cancellationToken) =>
        await users.FindById(request.Id, cancellationToken)
        ?? throw new NotFoundException("User", request.Id);
}
