using MediatR;
using Microsoft.EntityFrameworkCore;
using UserManagement.Application.Common.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Profiles.Responses;
using UserManagement.Core.Entities.Profiles;

namespace UserManagement.Application.Profiles.Queries;

public class GetPlayerProfileByNickNameQueryHandler(IUserManagementContext dbContext)
    : IRequestHandler<GetPlayerProfileByNickNameQuery, PlayerProfileResponse>
{
    public async Task<PlayerProfileResponse> Handle(
        GetPlayerProfileByNickNameQuery request,
        CancellationToken cancellationToken)
    {
        var normalized = PlayerProfileRules.NormalizeNickName(request.NickName);
        var profile = await dbContext.PlayerProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.NormalizedNickName == normalized, cancellationToken);

        return profile is null 
            ? throw new NotFoundException(nameof(PlayerProfile), request.NickName) 
            : PlayerProfileResponse.FromEntity(profile);
    }
}
