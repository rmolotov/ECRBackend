using Microsoft.EntityFrameworkCore;
using UserManagement.Core.Entities.Profiles;

namespace UserManagement.Application.Interfaces;

public interface IUserManagementContext
{
    DbSet<PlayerProfile> PlayerProfiles { get; set; }

    Task<IApplicationTransaction> BeginTransaction(CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
