using Microsoft.EntityFrameworkCore;
using SushiBarAPI.Models;

namespace SushiBarAPI.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Sushi> Sushis { get; set; }
    }
}
