using Microsoft.EntityFrameworkCore;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance.Repositories;
using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.Persistence.Repositories;

public class FeatureFlagHistoryRepository : Repository<FeatureFlagHistory>, IFeatureFlagHistoryRepository
{
    public FeatureFlagHistoryRepository(FeatureFlagDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<FeatureFlagHistory>> GetByFlagIdAsync(Guid flagId, CancellationToken cancellationToken = default)
    {
        return await _context.FlagHistories
            .AsNoTracking()
            .Where(h => h.FeatureFlagId == flagId)
            .OrderByDescending(h => h.ChangedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<FeatureFlagHistory>> GetByUserAsync(string userName, CancellationToken cancellationToken = default)
    {
        return await _context.FlagHistories
            .AsNoTracking()
            .Where(h => h.ChangedBy == userName)
            .OrderByDescending(h => h.ChangedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<FeatureFlagHistory>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        return await _context.FlagHistories
            .AsNoTracking()
            .Where(h => h.ChangedAt >= from && h.ChangedAt <= to)
            .OrderByDescending(h => h.ChangedAt)
            .ToListAsync(cancellationToken);
    }
}
