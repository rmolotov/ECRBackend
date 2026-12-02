using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared.Application.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Core.Entities.Profiles;

namespace UserManagement.Application.Profiles.Commands.UpdatePlayerProfile;

public class UpdatePlayerProfileCommandHandler(IUserManagementContext dbContext)
    : IRequestHandler<UpdatePlayerProfileCommand>
{
    public async Task Handle(UpdatePlayerProfileCommand request, CancellationToken cancellationToken)
    {
        var profile = await dbContext.PlayerProfiles.FirstOrDefaultAsync(
            playerProfile => playerProfile.Id == request.UserId,
            cancellationToken);

        if (profile is null)
            throw new NotFoundException(nameof(PlayerProfile), request.UserId);

        if (request.NickName is not null && request.NickName != profile.NickName)
        {
            await dbContext.EnsureNickNameIsFree(request.NickName, profile.Id, cancellationToken);
            profile.NickName = request.NickName;
            profile.NormalizedNickName = PlayerProfileRules.NormalizeNickName(request.NickName);
        }

        if (request.AvatarUrl is not null)
        {
            profile.AvatarUrl = request.AvatarUrl.Length == 0 
                ? null 
                : request.AvatarUrl;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
