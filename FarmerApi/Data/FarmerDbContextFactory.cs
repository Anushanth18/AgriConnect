using FarmerApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace FarmerApi.Data
{
    public class FarmerDbContextFactory
        : IDesignTimeDbContextFactory<FarmerDbContext>
    {
        public FarmerDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var connectionString =
                configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException(
                    "Database connection string is missing.");
            }

            var optionsBuilder =
                new DbContextOptionsBuilder<FarmerDbContext>();

            optionsBuilder.UseSqlServer(connectionString);

            return new FarmerDbContext(optionsBuilder.Options);
        }
    }
}
