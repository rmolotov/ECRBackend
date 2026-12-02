using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Application.Models.Common.Responses;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Roles.Queries;

public class GetRolesListQueryHandler(IRoleRepository rolesRepository)
    : IRequestHandler<GetRolesListQuery, GetPagedResponse<IdentityRole<Guid>>>
{
    public Task<GetPagedResponse<IdentityRole<Guid>>> Handle(
        GetRolesListQuery request,
        CancellationToken cancellationToken)
    {
        return rolesRepository.GetAll(request, cancellationToken);
    }
}
