using MediatR;

namespace UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Events;

public sealed record FeatureFlagDeletedNotification(
    Guid Id,
    string Key
) : INotification;
