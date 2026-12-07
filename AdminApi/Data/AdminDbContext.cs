using Microsoft.EntityFrameworkCore;
using AdminApi.Entities;

namespace AdminApi.Data
{
    public class AdminDbContext : DbContext
    {
        public AdminDbContext(DbContextOptions<AdminDbContext> options) : base(options)
        {
        }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<UserAccount> UserAccounts { get; set; }
        public DbSet<Activity> Activities { get; set; }
    }
}