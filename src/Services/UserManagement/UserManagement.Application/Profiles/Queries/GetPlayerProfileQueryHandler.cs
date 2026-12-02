using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared.Application.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Profiles.Responses;
using UserManagement.Core.Entities.Profiles;

namespace UserManagement.Application.Profiles.Queries;

public class GetPlayerProfileQueryHandler(IUserManagementContext dbContext)
    : IRequestHandler<GetPlayerProfileQuery, PlayerProfileResponse>
{
    public async Task<PlayerProfileResponse> Handle(GetPlayerProfileQuery request, CancellationToken cancellationToken)
    {
        var profile = await dbContext.PlayerProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(
                profile => profile.Id == request.Id, 
                cancellationToken);

        return profile is null 
            ? throw new NotFoundException(nameof(PlayerProfile), request.Id) 
            : PlayerProfileResponse.FromEntity(profile);
    }
}
