using MediatR;
using Shared.Application.Models.Common.Queries;
using Shared.Application.Models.Common.Responses;
using UserManagement.Application.Users.Responses;

namespace UserManagement.Application.Users.Queries;

public sealed record GetUsersListQuery : IRequest<GetPagedResponse<UserResponse>>, IPagedQuery
{
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
}
