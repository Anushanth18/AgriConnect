using AgriSupplierApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgriSupplierApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Supplier> Suppliers { get; set; }

        public DbSet<Inventory> Inventories { get; set; }

        public DbSet<Quotation> Quotations { get; set; }

        public DbSet<DeliveryRecord> Deliveries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Inventory>()
                .Property(i => i.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Quotation>()
                .Property(q => q.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Quotation>()
                .Property(q => q.TotalPrice)
                .HasPrecision(18, 2);
        }
    }
}