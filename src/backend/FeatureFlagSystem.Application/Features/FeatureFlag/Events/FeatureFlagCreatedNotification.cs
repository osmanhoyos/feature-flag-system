using MediatR;

namespace UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Events;

public sealed record FeatureFlagCreatedNotification(
    Guid Id,
    string Key,
    string Name
) : INotification;
