using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.Persistence.Repositories;

public class FeatureFlagRepository : Repository<FeatureFlag>
{
    private readonly FeatureFlagDbContext _context;

    public FeatureFlagRepository(FeatureFlagDbContext context) : base(context)
    {
        _context = context;
    }

    public new async Task<IReadOnlyList<FeatureFlag>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        return await _context.FeatureFlags
            .OrderByDescending(f => f.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FeatureFlag>> GetPagedByEnvironmentAsync(
        int page,
        int pageSize,
        Guid? environmentId,
        CancellationToken cancellationToken)
    {
        return await _context.FeatureFlags
            .AsNoTracking()
            .OrderByDescending(f => f.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public new async Task<FeatureFlag?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.FeatureFlags
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }

    public new async Task<FeatureFlag?> FirstOrDefaultAsync(Expression<Func<FeatureFlag, bool>> predicate, CancellationToken cancellationToken)
    {
        return await _context.FeatureFlags
            .FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public new async Task<bool> AnyAsync(Expression<Func<FeatureFlag, bool>> predicate, CancellationToken cancellationToken)
    {
        return await _context.FeatureFlags
            .AnyAsync(predicate, cancellationToken);
    }

    public async Task<int> CountByEnvironmentAsync(Guid? environmentId, CancellationToken cancellationToken)
    {
        var query = _context.FeatureFlags.AsQueryable();

        // TODO: When FlagEnvironmentSetting is implemented, add filtering:
        // if (environmentId.HasValue)
        // {
        //     query = query.Where(f => f.EnvironmentSettings.Any(es => es.EnvironmentId == environmentId.Value));
        // }

        return await query.CountAsync(cancellationToken);
    }
}
