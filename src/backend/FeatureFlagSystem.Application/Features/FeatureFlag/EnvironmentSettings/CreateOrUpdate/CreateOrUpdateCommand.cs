using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.SharedKernel.Messaging.Contracts;
using UnoSquare.FeatureFlagSystem.SharedKernel.Returns;
using System.Text.Json;

namespace UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.EnvironmentSettings.CreateOrUpdate;

public sealed record CreateOrUpdateCommand(
    Guid FeatureFlagId,
    Guid EnvironmentId,
    bool IsEnabled,
    int RolloutPercentage,
    List<string>? TargetedUserIds,
    List<string>? TargetedEmails
) : ICommand<Guid>;

internal sealed class CreateOrUpdateHandler : ICommandHandler<CreateOrUpdateCommand, Guid>
{
    private readonly IUnitOfWork _db;

    public CreateOrUpdateHandler(IUnitOfWork db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public async Task<Result<Guid>> Handle(CreateOrUpdateCommand request, CancellationToken cancellationToken)
    {
        var flag = await _db.FeatureFlags.GetByIdAsync(request.FeatureFlagId, cancellationToken);
        if (flag == null)
        {
            return Result.Failure<Guid>(new Error(
                Code: "FeatureFlag.NotFound",
                Message: "Feature flag not found"));
        }

        var environment = await _db.Environments.GetByIdAsync(request.EnvironmentId, cancellationToken);
        if (environment == null)
        {
            return Result.Failure<Guid>(new Error(
                Code: "Environment.NotFound",
                Message: "Environment not found"));
        }

        // Check if setting already exists
        var existingSetting = await _db.FlagEnvironmentSettings.GetByFlagAndEnvironmentAsync(
            request.FeatureFlagId,
            request.EnvironmentId,
            cancellationToken);

        if (existingSetting != null)
        {
            var updateParams = new Domain.Entities.FlagEnvironmentSetting.Operations.Update(
                IsEnabled: request.IsEnabled,
                RolloutPercentage: request.RolloutPercentage,
                TargetedUserIds: request.TargetedUserIds != null ? JsonSerializer.Serialize(request.TargetedUserIds) : null,
                TargetedEmails: request.TargetedEmails != null ? JsonSerializer.Serialize(request.TargetedEmails) : null
            );

            var updateResult = existingSetting.Update(updateParams);
            if (updateResult.IsFailure)
            {
                return Result.Failure<Guid>(updateResult.Error);
            }

            await _db.SaveChangesAsync(cancellationToken);
            return existingSetting.Id;
        }
        else
        {
            var createParams = new Domain.Entities.FlagEnvironmentSetting.Operations.Create(
                FeatureFlagId: request.FeatureFlagId,
                EnvironmentId: request.EnvironmentId,
                IsEnabled: request.IsEnabled,
                RolloutPercentage: request.RolloutPercentage,
                TargetedUserIds: request.TargetedUserIds != null ? JsonSerializer.Serialize(request.TargetedUserIds) : null,
                TargetedEmails: request.TargetedEmails != null ? JsonSerializer.Serialize(request.TargetedEmails) : null
            );

            var createResult = Domain.Entities.FlagEnvironmentSetting.Create(createParams);
            if (createResult.IsFailure)
            {
                return Result.Failure<Guid>(createResult.Error);
            }

            await _db.FlagEnvironmentSettings.AddAsync(createResult.Value, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);

            return createResult.Value.Id;
        }
    }
}
