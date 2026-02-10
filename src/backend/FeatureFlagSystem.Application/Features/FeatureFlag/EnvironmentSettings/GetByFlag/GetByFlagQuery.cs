using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.SharedKernel.Messaging.Contracts;
using UnoSquare.FeatureFlagSystem.SharedKernel.Returns;
using UnoSquare.FeatureFlagSystem.SharedKernel.Utilities;

namespace UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.EnvironmentSettings.GetByFlag;

public sealed record GetByFlagQuery(Guid FeatureFlagId) : IQuery<List<EnvironmentSettingDto>>;

public sealed record EnvironmentSettingDto(
    Guid Id,
    Guid EnvironmentId,
    string EnvironmentKey,
    string EnvironmentName,
    bool IsEnabled,
    int RolloutPercentage,
    List<string>? TargetedUserIds,
    List<string>? TargetedEmails
);

internal sealed class GetByFlagHandler : IQueryHandler<GetByFlagQuery, List<EnvironmentSettingDto>>
{
    private readonly IUnitOfWork _db;

    public GetByFlagHandler(IUnitOfWork db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public async Task<Result<List<EnvironmentSettingDto>>> Handle(GetByFlagQuery request, CancellationToken cancellationToken)
    {
        var environments = await _db.Environments.GetAllAsync(cancellationToken);
        var environmentsDict = environments.ToDictionary(e => e.Id);

        var allSettings = await _db.FlagEnvironmentSettings.GetAllAsync(cancellationToken);
        var flagSettings = allSettings.Where(s => s.FeatureFlagId == request.FeatureFlagId);

        var result = flagSettings.Select(s => new EnvironmentSettingDto(
            s.Id,
            s.EnvironmentId,
            environmentsDict[s.EnvironmentId].Key,
            environmentsDict[s.EnvironmentId].Name,
            s.IsEnabled,
            s.RolloutPercentage,
            JsonHelper.ParseJsonArrayOrNull(s.TargetedUserIds),
            JsonHelper.ParseJsonArrayOrNull(s.TargetedEmails)
        )).ToList();

        return Result.Success(result);
    }
}
