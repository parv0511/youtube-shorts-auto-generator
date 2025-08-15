using Microsoft.EntityFrameworkCore;
using ShortsBackend.Models;

namespace ShortsBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<VideoQueue> VideoQueue { get; set; } // Table mapping
    }
}
