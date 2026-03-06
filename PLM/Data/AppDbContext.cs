using Microsoft.EntityFrameworkCore;
using PLM.Models;

namespace PLM.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Utilisateurs { get; set; }
    }
}