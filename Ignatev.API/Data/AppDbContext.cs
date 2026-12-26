using Ignatev.Domain.Entites;
using Microsoft.EntityFrameworkCore;

namespace Ignatev.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Tech> Teches { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}