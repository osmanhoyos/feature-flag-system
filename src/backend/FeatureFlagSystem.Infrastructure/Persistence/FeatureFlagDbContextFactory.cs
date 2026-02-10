using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.Persistence;

/// <summary>
/// Design-time DbContext factory for EF Core migrations
/// </summary>
public class FeatureFlagDbContextFactory : IDesignTimeDbContextFactory<FeatureFlagDbContext>
{
    public FeatureFlagDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FeatureFlagDbContext>();
        
        // Use a default connection string for migrations
        // This will be overridden at runtime by appsettings.json
        optionsBuilder.UseSqlServer(
            "Server=localhost,1433;Database=FeatureFlagSystem;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True",
            b => b.MigrationsAssembly("UnoSquare.FeatureFlagSystem.Infrastructure"));

        return new FeatureFlagDbContext(optionsBuilder.Options);
    }
}
