using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyGame.Database.Entities;

namespace MyGame.Database.Configurations;

public class UserPermissionEntityConfiguration : IEntityTypeConfiguration<UserPermissionEntity>
{
    public void Configure(EntityTypeBuilder<UserPermissionEntity> builder)
    {
        builder.ToTable("UserPermissions");
        
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id).ValueGeneratedNever();
        
        builder.Property(x => x.Value)
            .IsRequired()
            .HasMaxLength(256);
        
        builder.HasOne(x => x.User)
            .WithMany(x => x.Claims)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}