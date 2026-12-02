using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared.Application.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Core.Entities.Profiles;

namespace UserManagement.Application.Profiles.Commands.CreatePlayerProfile;

public class CreatePlayerProfileCommandHandler(IUserManagementContext dbContext)
    : IRequestHandler<CreatePlayerProfileCommand>
{
    public async Task Handle(CreatePlayerProfileCommand request, CancellationToken cancellationToken)
    {
        var exists = await dbContext.PlayerProfiles.AnyAsync(
            profile => profile.Id == request.UserId,
            cancellationToken);

        if (exists)
            throw new ConflictException($"Profile of user {request.UserId} already exists");

        await dbContext.EnsureNickNameIsFree(request.NickName, request.UserId, cancellationToken);

        dbContext.PlayerProfiles.Add(
            new PlayerProfile
            {
                Id = request.UserId,
                NickName = request.NickName,
                NormalizedNickName = PlayerProfileRules.NormalizeNickName(request.NickName),
                CreatedAt = DateTime.UtcNow
            });

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
