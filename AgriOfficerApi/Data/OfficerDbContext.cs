using AgriOfficerApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgriOfficerApi.Data;

public class OfficerDbContext : DbContext
{
    public OfficerDbContext(DbContextOptions<OfficerDbContext> options)
        : base(options)
    {
    }

    public DbSet<FarmerVerification> FarmerVerifications =>
        Set<FarmerVerification>();

    public DbSet<ComplianceRecord> ComplianceRecords =>
        Set<ComplianceRecord>();

    public DbSet<Recommendation> Recommendations =>
        Set<Recommendation>();

    public DbSet<VerificationRecord> VerificationRecords =>
        Set<VerificationRecord>();

    public DbSet<OfficerAccount> OfficerAccounts =>
        Set<OfficerAccount>();

    public DbSet<SupplyWorkflowReview> SupplyWorkflowReviews =>
        Set<SupplyWorkflowReview>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FarmerVerification>()
            .HasIndex(v => v.RegistrationKey).IsUnique()
            .HasFilter("[RegistrationKey] IS NOT NULL");

        modelBuilder.Entity<FarmerVerification>()
            .Property(v => v.Status).IsConcurrencyToken();

        modelBuilder.Entity<OfficerAccount>()
            .HasIndex(account => account.Email)
            .IsUnique();

        modelBuilder.Entity<VerificationRecord>()
            .HasOne(v => v.Verification)
            .WithMany()
            .HasForeignKey(v => v.VerificationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}