using ValeAtivos324210793.Models;
using Microsoft.EntityFrameworkCore;

namespace ValeAtivos324210793.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Equipamentos> Equipamentos { get; set; }
    }
}
