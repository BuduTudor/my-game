using Microsoft.EntityFrameworkCore;
using MyGame.Database.Entities;

namespace MyGame.Database;

public class MyGameContext(DbContextOptions<MyGameContext> options) : DbContext(options)
{
    public DbSet<UserEntity> Users { get; set; }
    public DbSet<PackageEntity> Packages { get; set; }
    public DbSet<SessionEntity> Sessions { get; set; }
    public DbSet<SessionGameStateEntity> SessionState { get; set; }
    public DbSet<SessionEventEntity> SessionEvents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyGameContext).Assembly);
    }
}
