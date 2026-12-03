using Microsoft.EntityFrameworkCore;
using FarmerApi.Entities;

namespace FarmerApi.Data
{
    public class FarmerDbContext : DbContext
    {
        public FarmerDbContext(DbContextOptions<FarmerDbContext> options)
            : base(options)
        {
        }

        public DbSet<Farmer> Farmers { get; set; }
        public DbSet<Crop> Crops { get; set; }
        public DbSet<FarmerRequest> FarmerRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<FarmerRequest>()
                .HasOne(fr => fr.Farmer)
                .WithMany()
                .HasForeignKey(fr => fr.FarmerId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}