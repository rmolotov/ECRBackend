using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserManagement.Core.Entities.Profiles;
using UserManagement.Persistence.Identity;

namespace UserManagement.Persistence.EntityTypeConfigurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder
            .HasOne<PlayerProfile>()
            .WithOne()
            .HasForeignKey<PlayerProfile>(profile => profile.Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
