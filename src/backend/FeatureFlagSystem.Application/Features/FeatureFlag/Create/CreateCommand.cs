using MediatR;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Events;
using UnoSquare.FeatureFlagSystem.Domain.Enums;
using UnoSquare.FeatureFlagSystem.SharedKernel.Messaging.Contracts;
using UnoSquare.FeatureFlagSystem.SharedKernel.Returns;

namespace UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Create;

public sealed record CreateCommand(
    string Name,
    string Key,
    string? Description,
    FlagType Type,
    string CreatedBy
) : ICommand<Guid>;

internal sealed class CreateCommandHandler : ICommandHandler<CreateCommand, Guid>
{
    private readonly IUnitOfWork _db;
    private readonly IPublisher _publisher;

    public CreateCommandHandler(IUnitOfWork db, IPublisher publisher)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
    }

    public async Task<Result<Guid>> Handle(CreateCommand request, CancellationToken cancellationToken)
    {
        var validator = new CreateCommandValidator(_db);

        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (validationResult.Errors.Count > 0)
        {
            return Result.Failure<Guid>(new Error(
                Code: "FeatureFlag.Create",
                Message: $"The feature flag could not be created: {string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage))}"));
        }

        var createParams = new Domain.Entities.FeatureFlag.Operations.Create(
            Name: request.Name,
            Key: request.Key,
            Description: request.Description,
            Type: request.Type,
            CreatedBy: request.CreatedBy
        );

        var result = Domain.Entities.FeatureFlag.Create(createParams);

        if (result.IsFailure)
        {
            return Result.Failure<Guid>(result.Error);
        }

        await _db.FeatureFlags.AddAsync(result.Value, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);

        // Publish notification
        await _publisher.Publish(new FeatureFlagCreatedNotification(
            Id: result.Value.Id,
            Key: result.Value.Key,
            Name: result.Value.Name
        ), cancellationToken);

        return result.Value.Id;
    }
}