using MediatR;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Events;
using UnoSquare.FeatureFlagSystem.Domain.Enums;
using UnoSquare.FeatureFlagSystem.SharedKernel.Messaging.Contracts;
using UnoSquare.FeatureFlagSystem.SharedKernel.Returns;

namespace UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Update;

public sealed record UpdateCommand(
    Guid Id,
    string Name,
    string Key,
    string? Description,
    FlagType Type,
    string UpdatedBy
) : ICommand<bool>;

internal sealed class UpdateCommandHandler : ICommandHandler<UpdateCommand, bool>
{
    private readonly IUnitOfWork _db;
    private readonly IPublisher _publisher;

    public UpdateCommandHandler(IUnitOfWork db, IPublisher publisher)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
    }

    public async Task<Result<bool>> Handle(UpdateCommand request, CancellationToken cancellationToken)
    {
        var validator = new UpdateCommandValidator(_db);

        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (validationResult.Errors.Count > 0)
        {
            return Result.Failure<bool>(new Error(
                Code: "FeatureFlag.Update",
                Message: $"The feature flag could not be updated: {string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage))}"));
        }

        var existingFlag = await _db.FeatureFlags.GetByIdAsync(request.Id, cancellationToken);
        if (existingFlag == null)
        {
            return Result.Failure<bool>(new Error(
                Code: "FeatureFlag.NotFound",
                Message: "Feature flag not found"));
        }

        var updateParams = new Domain.Entities.FeatureFlag.Operations.Update(
            Name: request.Name,
            Key: request.Key,
            Description: request.Description,
            Type: request.Type,
            CreatedBy: request.UpdatedBy
        );

        var result = existingFlag.Update(updateParams);

        if (result.IsFailure)
        {
            return Result.Failure<bool>(result.Error);
        }

        await _db.FeatureFlags.UpdateAsync(result.Value, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);

        // Publish notification
        await _publisher.Publish(new FeatureFlagUpdatedNotification(
            Id: result.Value.Id,
            Key: result.Value.Key,
            Name: result.Value.Name
        ), cancellationToken);

        return true;
    }
}
