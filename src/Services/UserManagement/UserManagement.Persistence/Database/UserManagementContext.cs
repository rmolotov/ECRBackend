using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UserManagement.Application.Interfaces;
using UserManagement.Core.Entities.Profiles;
using UserManagement.Persistence.EntityTypeConfigurations;
using UserManagement.Persistence.Identity;

namespace UserManagement.Persistence.Database;

public class UserManagementContext(DbContextOptions<UserManagementContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options), IUserManagementContext
{
    public DbSet<PlayerProfile> PlayerProfiles { get; set; }

    public async Task<IApplicationTransaction> BeginTransaction(CancellationToken cancellationToken)
    {
        var transaction = await Database.BeginTransactionAsync(cancellationToken);
        
        return new ApplicationTransactionAdapter(transaction);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfiguration(new ApplicationUserConfiguration());
        builder.ApplyConfiguration(new PlayerProfileConfiguration());
    }
}
