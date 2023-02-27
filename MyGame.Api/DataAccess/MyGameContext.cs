using Microsoft.EntityFrameworkCore;
using MyGame.Api.Entities;

namespace MyGame.Api.DataAccess
{
    public class MyGameContext : DbContext
    {
        public MyGameContext(DbContextOptions<MyGameContext> options) : base(options)
        {
        }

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
                entity.Property(x => x.Checksum)
                    .IsRequired()
                    .HasMaxLength(1024);
                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(128);
                entity.Property(x => x.PackageJson)
                    .IsRequired();
                entity.Ignore(x => x.Package);
                entity.HasOne(x => x.UploadedByUser)
                    .WithMany(x => x.Packages)
                    .HasForeignKey(x => x.UploadedByUserId)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<SessionEntity>(entity =>
            {
                entity.ToTable("Sessions");
                entity.Property(x => x.Id).ValueGeneratedNever();
                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(128);
                entity.HasOne(x => x.Package).WithMany(x => x.Sessions)
                    .HasForeignKey(x => x.PackageId)
                    .OnDelete(DeleteBehavior.ClientSetNull);
                entity.HasOne(x => x.Showman).WithMany(x => x.ShowmanSessions)
                    .HasForeignKey(x => x.ShowmanId)
                    .OnDelete(DeleteBehavior.ClientSetNull);

                entity.HasMany(x => x.Players).WithMany(x => x.PlayerSessions)
                    .UsingEntity<Dictionary<string, object>>(
                        "SessionPlayers",
                        r => r.HasOne<UserEntity>().WithMany()
                            .HasForeignKey("PlayerId")
                            .OnDelete(DeleteBehavior.ClientSetNull),
                        l => l.HasOne<SessionEntity>().WithMany()
                            .HasForeignKey("SessionId")
                            .OnDelete(DeleteBehavior.ClientSetNull),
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
                    .OnDelete(DeleteBehavior.ClientSetNull);
                entity.Ignore(x => x.State);
            });

            modelBuilder.Entity<UserEntity>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).ValueGeneratedNever();
                entity.Property(x => x.NickName).HasMaxLength(128);
                entity.Property(x => x.Username)
                    .IsRequired()
                    .HasMaxLength(128);
                entity.Property(x => x.Password)
                    .IsRequired()
                    .HasMaxLength(1024);
                entity.Ignore(x => x.DisplayName);
            });
        }
    }
}
