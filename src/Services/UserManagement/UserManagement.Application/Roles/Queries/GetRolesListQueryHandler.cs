using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Application.Models.Common.Responses;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Roles.Queries;

public class GetRolesListQueryHandler(IRoleService roles)
    : IRequestHandler<GetRolesListQuery, GetPagedResponse<IdentityRole<Guid>>>
{
    public Task<GetPagedResponse<IdentityRole<Guid>>> Handle(
        GetRolesListQuery request,
        CancellationToken cancellationToken)
    {
        return roles.GetAll(request, cancellationToken);
    }
}
