using Microsoft.EntityFrameworkCore;
using UnoSquare.FeatureFlagSystem.Infrastructure.Persistence;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.Data;

/// <summary>
/// Seeds initial data for development environment
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(FeatureFlagDbContext context)
    {
        if (await context.Environments.AnyAsync())
        {
            return;
        }

        var environments = new[]
        {
            new Domain.Entities.Environment
            {
                Id = Guid.NewGuid(),
                Name = "Development",
                Key = "dev",
                Description = "Development environment for testing new features",
                IsActive = true,
                DisplayOrder = 1
            },
            new Domain.Entities.Environment
            {
                Id = Guid.NewGuid(),
                Name = "Staging",
                Key = "staging",
                Description = "Pre-production environment for final validation",
                IsActive = true,
                DisplayOrder = 2
            },
            new Domain.Entities.Environment
            {
                Id = Guid.NewGuid(),
                Name = "Production",
                Key = "prod",
                Description = "Live production environment",
                IsActive = true,
                DisplayOrder = 3
            }
        };

        await context.Environments.AddRangeAsync(environments);
        await context.SaveChangesAsync();
    }
}
