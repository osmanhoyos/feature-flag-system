using Microsoft.EntityFrameworkCore;
using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.Persistence;

/// <summary>
/// Database context for feature flag service
/// </summary>
public class FeatureFlagDbContext : DbContext
{
    public FeatureFlagDbContext(DbContextOptions<FeatureFlagDbContext> options) : base(options)
    {
    }

    public DbSet<FeatureFlag> FeatureFlags => Set<FeatureFlag>();
    public DbSet<Domain.Entities.Environment> Environments => Set<Domain.Entities.Environment>();
    public DbSet<FlagEnvironmentSetting> FlagEnvironmentSettings => Set<FlagEnvironmentSetting>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<FeatureFlagTag> FlagTags => Set<FeatureFlagTag>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<FeatureFlagHistory> FlagHistories => Set<FeatureFlagHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FeatureFlagDbContext).Assembly);

        // Global query filter for soft delete
        modelBuilder.Entity<FeatureFlag>()
            .HasQueryFilter(f => f.DeletedAt == null);
    }
}
