using Microsoft.EntityFrameworkCore;
using QLConnector.Models;

namespace QLConnector.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<SavedQueryModel> SavedQueries { get; set; }
    }
}
