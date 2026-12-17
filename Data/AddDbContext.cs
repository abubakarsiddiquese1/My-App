using Microsoft.EntityFrameworkCore;
using My_App.Models;

namespace My_App.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
    }
}