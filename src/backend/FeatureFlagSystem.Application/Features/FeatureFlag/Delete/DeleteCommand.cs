using MediatR;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Events;
using UnoSquare.FeatureFlagSystem.SharedKernel.Messaging.Contracts;
using UnoSquare.FeatureFlagSystem.SharedKernel.Returns;

namespace UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Delete;

public sealed record DeleteCommand(
    Guid Id,
    string DeletedBy
) : ICommand<bool>;

internal sealed class DeleteCommandHandler : ICommandHandler<DeleteCommand, bool>
{
    private readonly IUnitOfWork _db;
    private readonly IPublisher _publisher;

    public DeleteCommandHandler(IUnitOfWork db, IPublisher publisher)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
    }

    public async Task<Result<bool>> Handle(DeleteCommand request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
        {
            return Result.Failure<bool>(new Error(
                Code: "FeatureFlag.Delete.InvalidId",
                Message: "Invalid feature flag ID"));
        }

        var existingFlag = await _db.FeatureFlags.GetByIdAsync(request.Id, cancellationToken);

        if (existingFlag == null)
        {
            return Result.Failure<bool>(new Error(
                Code: "FeatureFlag.NotFound",
                Message: "Feature flag not found"));
        }

        var result = existingFlag.Delete(request.DeletedBy);

        if (result.IsFailure)
        {
            return Result.Failure<bool>(result.Error);
        }

        await _db.FeatureFlags.UpdateAsync(result.Value, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);

        // Publish notification
        await _publisher.Publish(new FeatureFlagDeletedNotification(
            Id: result.Value.Id,
            Key: result.Value.Key
        ), cancellationToken);

        return true;
    }
}
