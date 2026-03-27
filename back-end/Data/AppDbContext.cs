using Microsoft.EntityFrameworkCore;
using back_end.Domain;

namespace back_end.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        // test 
        public DbSet<User> Users { get; set; }
    }
}