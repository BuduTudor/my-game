using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyGame.Database.Entities;

namespace MyGame.Database.Configurations;

public class SessionGameStateEntityConfiguration : IEntityTypeConfiguration<SessionGameStateEntity>
{
    public void Configure(EntityTypeBuilder<SessionGameStateEntity> builder)
    {
        builder.ToTable("SessionState");
        
        builder.HasKey(x => x.SessionId);
        builder.Property(x => x.SessionId).ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasMaxLength(128);
        
        builder.HasOne(x => x.Session)
            .WithOne(x => x.GameState)
            .HasForeignKey<SessionGameStateEntity>(x => x.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}