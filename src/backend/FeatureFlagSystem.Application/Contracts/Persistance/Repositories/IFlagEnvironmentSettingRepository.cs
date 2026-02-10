using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance.Repositories;

public interface IFlagEnvironmentSettingRepository : IRepository<FlagEnvironmentSetting>
{
    Task<FlagEnvironmentSetting?> GetByFlagAndEnvironmentAsync(
        Guid featureFlagId,
        Guid environmentId,
        CancellationToken cancellationToken = default);

    Task<List<FlagEnvironmentSetting>> GetByFlagKeyAndEnvironmentAsync(
        string flagKey,
        string environmentKey,
        CancellationToken cancellationToken = default);

    Task<List<FlagEnvironmentSetting>> GetByEnvironmentAsync(
        Guid environmentId,
        CancellationToken cancellationToken = default);
}
