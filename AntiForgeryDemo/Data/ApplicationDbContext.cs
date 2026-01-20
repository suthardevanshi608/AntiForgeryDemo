using Microsoft.EntityFrameworkCore;
using AntiForgeryDemo.Models;
namespace AntiForgeryDemo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options) : base(options)
        {

        }
        public DbSet<User>Users { get; set; }
    }
}
