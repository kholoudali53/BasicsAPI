using BasicsAPI.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicsAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> Options):base(Options) // DbContextOptions : setup app
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Items> Items { get; set; }
    }
}
