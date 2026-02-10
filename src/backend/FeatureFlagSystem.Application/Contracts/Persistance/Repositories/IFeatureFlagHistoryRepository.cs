using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance.Repositories;

public interface IFeatureFlagHistoryRepository : IRepository<FeatureFlagHistory>
{
    Task<IEnumerable<FeatureFlagHistory>> GetByFlagIdAsync(Guid flagId, CancellationToken cancellationToken = default);
    Task<IEnumerable<FeatureFlagHistory>> GetByUserAsync(string userName, CancellationToken cancellationToken = default);
    Task<IEnumerable<FeatureFlagHistory>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
}
