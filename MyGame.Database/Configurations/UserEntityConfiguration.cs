using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyGame.Database.Entities;

namespace MyGame.Database.Configurations;

public class UserEntityConfiguration : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        builder.ToTable("Users");
        
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        
        builder.Property(x => x.Username)
            .IsRequired()
            .HasMaxLength(128);

        builder.HasIndex(x => x.Username)
            .IsUnique();
        
        builder.Property(x => x.NickName)
            .IsRequired()
            .HasMaxLength(128);
        
        builder.Property(x => x.Password)
            .IsRequired()
            .HasMaxLength(1024);
        
        builder.Property(x => x.Language)
            .IsRequired()
            .HasMaxLength(8);
        
        builder.Property(x => x.NickName)
            .HasMaxLength(128);

        builder.Property(x => x.Avatar)
            .HasMaxLength(512);
    }
}