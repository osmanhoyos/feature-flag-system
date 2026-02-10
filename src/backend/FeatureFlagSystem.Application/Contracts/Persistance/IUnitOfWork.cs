using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance.Repositories;
using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;

public interface IUnitOfWork
{
    IRepository<FeatureFlag> FeatureFlags { get; }
    IRepository<Domain.Entities.Environment> Environments { get; }
    IFlagEnvironmentSettingRepository FlagEnvironmentSettings { get; }
    IRepository<Tag> Tags { get; }
    IAuditLogRepository AuditLogs { get; }
    IFeatureFlagHistoryRepository FlagHistories { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
