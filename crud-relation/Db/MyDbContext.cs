using crud_relation.Models;
using Microsoft.EntityFrameworkCore;

namespace crud_relation.Db
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }
        public DbSet<Teachers> Teachers { get; set; }
        public DbSet<Students> Students { get; set; }
    }
}
