using Microsoft.EntityFrameworkCore;
using project.MODELS;

namespace project.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<To_Do> To_dos { get; set; }
    }
}
