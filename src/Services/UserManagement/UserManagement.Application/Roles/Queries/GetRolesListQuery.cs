using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Application.Models.Common.Queries;
using Shared.Application.Models.Common.Responses;

namespace UserManagement.Application.Roles.Queries;

public sealed record GetRolesListQuery : IRequest<GetPagedResponse<IdentityRole<Guid>>>, IPagedQuery
{
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
}
