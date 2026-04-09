using gastrackerapp.Models;
using Microsoft.EntityFrameworkCore;

namespace gastrackerapp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<CachedSearch> CachedSearches { get; set; }
    }
}
