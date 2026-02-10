using MediatR;
using Microsoft.AspNetCore.SignalR;
using UnoSquare.FeatureFlagSystem.Api.Hubs;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Events;

namespace UnoSquare.FeatureFlagSystem.Api.Handlers;

public sealed class FeatureFlagNotificationHandler :
    INotificationHandler<FeatureFlagCreatedNotification>,
    INotificationHandler<FeatureFlagUpdatedNotification>,
    INotificationHandler<FeatureFlagDeletedNotification>
{
    private readonly IHubContext<FlagNotificationHub> _hubContext;
    private readonly ILogger<FeatureFlagNotificationHandler> _logger;

    public FeatureFlagNotificationHandler(
        IHubContext<FlagNotificationHub> hubContext,
        ILogger<FeatureFlagNotificationHandler> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task Handle(FeatureFlagCreatedNotification notification, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Broadcasting flag created: {Key}", notification.Key);
            
            await _hubContext.Clients.All.SendAsync(
                "FlagCreated",
                new
                {
                    id = notification.Id,
                    key = notification.Key,
                    name = notification.Name
                },
                cancellationToken);

            await _hubContext.Clients.Group($"flag-{notification.Key}")
                .SendAsync("FlagCreated", notification.Key, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error broadcasting flag created notification");
        }
    }

    public async Task Handle(FeatureFlagUpdatedNotification notification, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Broadcasting flag updated: {Key}, Name: {Name}", 
                notification.Key, notification.Name);
            
            await _hubContext.Clients.All.SendAsync(
                "FlagChanged",
                new
                {
                    id = notification.Id,
                    key = notification.Key,
                    name = notification.Name
                },
                cancellationToken);

            await _hubContext.Clients.Group($"flag-{notification.Key}")
                .SendAsync("FlagChanged", notification.Key, notification.Name, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error broadcasting flag updated notification");
        }
    }

    public async Task Handle(FeatureFlagDeletedNotification notification, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Broadcasting flag deleted: {Key}", notification.Key);
            
            await _hubContext.Clients.All.SendAsync(
                "FlagDeleted",
                new
                {
                    id = notification.Id,
                    key = notification.Key
                },
                cancellationToken);

            await _hubContext.Clients.Group($"flag-{notification.Key}")
                .SendAsync("FlagDeleted", notification.Key, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error broadcasting flag deleted notification");
        }
    }
}
