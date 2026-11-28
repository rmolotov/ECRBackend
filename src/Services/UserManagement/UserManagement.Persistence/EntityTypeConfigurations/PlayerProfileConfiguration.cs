using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserManagement.Application;
using UserManagement.Core.Entities.Profiles;

namespace UserManagement.Persistence.EntityTypeConfigurations;

public class PlayerProfileConfiguration : IEntityTypeConfiguration<PlayerProfile>
{
    public void Configure(EntityTypeBuilder<PlayerProfile> builder)
    {
        builder.ToTable("PlayerProfiles");

        builder.HasKey(profile => profile.Id);
        builder
            .Property(profile => profile.Id)
            .ValueGeneratedNever();

        builder
            .Property(profile => profile.NickName)
            .IsRequired()
            .HasMaxLength(Constants.PlayerProfile.NickName.MaxLength);
        builder
            .Property(profile => profile.NormalizedNickName)
            .IsRequired()
            .HasMaxLength(Constants.PlayerProfile.NickName.MaxLength);
        builder
            .HasIndex(profile => profile.NormalizedNickName)
            .IsUnique();

        builder
            .Property(profile => profile.AvatarUrl)
            .HasMaxLength(Constants.PlayerProfile.AvatarUrl.MaxLength);
    }
}
