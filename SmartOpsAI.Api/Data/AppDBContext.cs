using Microsoft.EntityFrameworkCore;
using SmartOpsAI.Api.Models;
namespace SmartOpsAI.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
       : base(options) { }
        public DbSet<User> Users => Set<User>();
    }
}
