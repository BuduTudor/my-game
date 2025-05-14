using Microsoft.EntityFrameworkCore;
using MyGame.Database.Entities;

namespace MyGame.Database;

public class MyGameContext(DbContextOptions<MyGameContext> options) : DbContext(options)
{
    public DbSet<UserEntity> Users { get; set; }
    public DbSet<PackageEntity> Packages { get; set; }
    public DbSet<SessionEntity> Sessions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PackageEntity>(entity =>
        {
            entity.ToTable("Packages");
            entity.Property(x => x.Id).ValueGeneratedNever();
            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(128);
            entity.Property(x => x.Checksum)
                .IsRequired()
                .HasMaxLength(1024);

            entity.Property(x => x.UploadedPath)
                .IsRequired()
                .HasMaxLength(512);
            
            entity.Property(x => x.ProcessedPath)
                .HasMaxLength(512);
            
            entity.Property(x => x.ProcessingMessage)
                .HasMaxLength(256);

            entity.HasOne(x => x.User)
                .WithMany(x => x.Packages)
                .HasForeignKey(x => x.UserId);
        });

        modelBuilder.Entity<SessionEntity>(entity =>
        {
            entity.ToTable("Sessions");
            entity.Property(x => x.Id).ValueGeneratedNever();
            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(128);
            entity.HasOne(x => x.Package).WithMany(x => x.Sessions)
                .HasForeignKey(x => x.PackageId);
            entity.HasOne(x => x.Showman).WithMany(x => x.ShowmanSessions)
                .HasForeignKey(x => x.ShowmanId);

            entity.HasMany(x => x.Players).WithMany(x => x.PlayerSessions)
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
        });

        modelBuilder.Entity<SessionStateEntity>(entity =>
        {
            entity.ToTable("SessionState");
            entity.HasKey(x => x.SessionId);
            entity.Property(x => x.SessionId).ValueGeneratedNever();
            entity.HasOne(x => x.Session).WithOne(x => x.State)
                .HasForeignKey<SessionStateEntity>(x => x.SessionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserEntity>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedNever();
            entity.Property(x => x.NickName).HasMaxLength(128);
            entity.Property(x => x.Username)
                .IsRequired()
                .HasMaxLength(128);
            entity.Property(x => x.Password)
                .IsRequired()
                .HasMaxLength(1024);
            entity.Property(x => x.Language)
                .IsRequired()
                .HasMaxLength(8);

            entity.Property(x => x.Avatar)
                .HasMaxLength(512);
        });

        modelBuilder.Entity<UserPermissionEntity>(entity =>
        {
            entity.ToTable("UserPermissions");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedNever();
            entity.Property(x => x.Value).HasMaxLength(256);
            entity.HasOne(x => x.User)
                .WithMany(x => x.Claims)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
