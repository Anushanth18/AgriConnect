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

            // Crop decimal precision
            modelBuilder.Entity<Crop>()
                .Property(c => c.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Crop>()
                .Property(c => c.Quantity)
                .HasPrecision(18, 2);

            // FarmerRequest decimal precision
            modelBuilder.Entity<FarmerRequest>()
                .Property(fr => fr.RequestedQuantity)
                .HasPrecision(18, 2);

            // Farmer relationship
            modelBuilder.Entity<FarmerRequest>()
                .HasOne(fr => fr.Farmer)
                .WithMany()
                .HasForeignKey(fr => fr.FarmerId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
