using Microsoft.EntityFrameworkCore;
using MyWebAPIApp.Models;

namespace MyWebAPIApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<PersonTransaction> PersonTransactions { get; set; }
    }
}