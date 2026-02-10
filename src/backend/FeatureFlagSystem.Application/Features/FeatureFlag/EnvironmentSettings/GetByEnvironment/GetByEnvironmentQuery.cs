using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.SharedKernel.Messaging.Contracts;
using UnoSquare.FeatureFlagSystem.SharedKernel.Returns;
using UnoSquare.FeatureFlagSystem.SharedKernel.Utilities;

namespace UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.EnvironmentSettings.GetByEnvironment;

public sealed record GetByEnvironmentQuery(string Environment) : IQuery<List<FlagWithSettingDto>>;

public sealed record FlagWithSettingDto(
    Guid Id,
    string Key,
    string Name,
    string? Description,
    string Type,
    FlagEnvironmentSettingDto? EnvironmentSetting
);

public sealed record FlagEnvironmentSettingDto(
    Guid Id,
    bool IsEnabled,
    int RolloutPercentage,
    List<string>? TargetedUserIds,
    List<string>? TargetedEmails
);

internal sealed class GetByEnvironmentHandler : IQueryHandler<GetByEnvironmentQuery, List<FlagWithSettingDto>>
{
    private readonly IUnitOfWork _db;

    public GetByEnvironmentHandler(IUnitOfWork db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public async Task<Result<List<FlagWithSettingDto>>> Handle(GetByEnvironmentQuery request, CancellationToken cancellationToken)
    {
        var environments = await _db.Environments.GetAllAsync(cancellationToken);
        var environment = environments.FirstOrDefault(e => e.Key == request.Environment);

        if (environment == null)
        {
            return Result.Failure<List<FlagWithSettingDto>>(new Error(
                Code: "Environment.NotFound",
                Message: $"Environment with key '{request.Environment}' not found"));
        }

        var flags = await _db.FeatureFlags.GetAllAsync(cancellationToken);
        
        var settings = await _db.FlagEnvironmentSettings.GetByEnvironmentAsync(environment.Id, cancellationToken);
        var settingsDict = settings.ToDictionary(s => s.FeatureFlagId);

        var result = flags.Select(f => new FlagWithSettingDto(
            f.Id,
            f.Key,
            f.Name,
            f.Description,
            f.Type.ToString(),
            settingsDict.ContainsKey(f.Id)
                ? new FlagEnvironmentSettingDto(
                    settingsDict[f.Id].Id,
                    settingsDict[f.Id].IsEnabled,
                    settingsDict[f.Id].RolloutPercentage,
                    JsonHelper.ParseJsonArrayOrNull(settingsDict[f.Id].TargetedUserIds),
                    JsonHelper.ParseJsonArrayOrNull(settingsDict[f.Id].TargetedEmails)
                )
                : null
        )).ToList();

        return Result.Success(result);
    }
}
