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
    }
}
