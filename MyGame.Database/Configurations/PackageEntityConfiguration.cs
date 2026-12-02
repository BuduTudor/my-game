using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyGame.Database.Entities;

namespace MyGame.Database.Configurations;

public class PackageEntityConfiguration : IEntityTypeConfiguration<PackageEntity>
{
    public void Configure(EntityTypeBuilder<PackageEntity> builder)
    {
        builder.ToTable("Packages");
        builder.Property(x => x.Id).ValueGeneratedNever();
        
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(128);
        
        builder.Property(x => x.Checksum)
            .IsRequired()
            .HasMaxLength(1024);

        builder.Property(x => x.UploadedPath)
            .IsRequired()
            .HasMaxLength(512);
            
        builder.Property(x => x.ProcessedPath)
            .HasMaxLength(512);
            
        builder.Property(x => x.ProcessingMessage)
            .HasMaxLength(256);

        builder.HasOne(x => x.User)
            .WithMany(x => x.Packages)
            .HasForeignKey(x => x.UserId);
    }
}