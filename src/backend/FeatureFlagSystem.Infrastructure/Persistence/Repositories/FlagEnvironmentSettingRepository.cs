using Microsoft.EntityFrameworkCore;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance.Repositories;
using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.Persistence.Repositories;

public class FlagEnvironmentSettingRepository : Repository<FlagEnvironmentSetting>, IFlagEnvironmentSettingRepository
{
    private readonly FeatureFlagDbContext _context;

    public FlagEnvironmentSettingRepository(FeatureFlagDbContext context) : base(context)
    {
    }

    public async Task<FlagEnvironmentSetting?> GetByFlagAndEnvironmentAsync(
        Guid featureFlagId,
        Guid environmentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.FlagEnvironmentSettings
            .Include(s => s.FeatureFlag)
            .Include(s => s.Environment)
            .FirstOrDefaultAsync(
                s => s.FeatureFlagId == featureFlagId && s.EnvironmentId == environmentId,
                cancellationToken);
    }

    public async Task<List<FlagEnvironmentSetting>> GetByFlagKeyAndEnvironmentAsync(
        string flagKey,
        string environmentKey,
        CancellationToken cancellationToken = default)
    {
        return await _context.FlagEnvironmentSettings
            .Include(s => s.FeatureFlag)
            .Include(s => s.Environment)
            .Where(s => s.FeatureFlag.Key == flagKey && s.Environment.Key == environmentKey)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<FlagEnvironmentSetting>> GetByEnvironmentAsync(
        Guid environmentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.FlagEnvironmentSettings
            .Include(s => s.FeatureFlag)
            .Where(s => s.EnvironmentId == environmentId)
            .ToListAsync(cancellationToken);
    }
}
