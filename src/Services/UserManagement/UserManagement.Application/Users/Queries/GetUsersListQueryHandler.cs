using MediatR;
using Shared.Application.Models.Common.Responses;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Users.Responses;

namespace UserManagement.Application.Users.Queries;

public class GetUsersListQueryHandler(IUserRepository users)
    : IRequestHandler<GetUsersListQuery, GetPagedResponse<UserResponse>>
{
    public Task<GetPagedResponse<UserResponse>> Handle(GetUsersListQuery request, CancellationToken cancellationToken)
    {
        return users.GetAll(request, cancellationToken);
    }
}
