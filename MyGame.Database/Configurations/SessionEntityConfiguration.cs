using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyGame.Database.Entities;

namespace MyGame.Database.Configurations;

public class SessionEntityConfiguration : IEntityTypeConfiguration<SessionEntity>
{
    public void Configure(EntityTypeBuilder<SessionEntity> builder)
    {
        builder.ToTable("Sessions");
        
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(128);
        
        builder.HasOne(x => x.Package)
            .WithMany(x => x.Sessions)
            .HasForeignKey(x => x.PackageId)
            .HasPrincipalKey(x => x.Id);
        
        builder.HasOne(x => x.Showman)
            .WithMany(x => x.ShowmanSessions)
            .HasForeignKey(x => x.ShowmanId)
            .HasPrincipalKey(x => x.Id);

        builder.HasMany(x => x.Players)
            .WithMany(x => x.PlayerSessions)
            .UsingEntity<Dictionary<string, object>>(
                "SessionPlayers",
                r => r.HasOne<UserEntity>().WithMany()
                    .HasForeignKey("PlayerId")
                    .OnDelete(DeleteBehavior.Cascade),
                l => l.HasOne<SessionEntity>().WithMany()
                    .HasForeignKey("SessionId")
                    .OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.HasKey("SessionId", "PlayerId");
                    j.ToTable("SessionPlayers");
                });
    }
}