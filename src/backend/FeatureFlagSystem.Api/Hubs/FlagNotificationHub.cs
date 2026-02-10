using Microsoft.AspNetCore.SignalR;

namespace UnoSquare.FeatureFlagSystem.Api.Hubs;

/// <summary>
/// SignalR hub for real-time flag notifications
/// </summary>
public class FlagNotificationHub : Hub
{
    /// <summary>
    /// Notifies clients about flag changes
    /// </summary>
    public async Task NotifyFlagChanged(string flagKey, bool isEnabled)
    {
        await Clients.All.SendAsync("FlagChanged", flagKey, isEnabled);
    }

    /// <summary>
    /// Notifies clients about flag creation
    /// </summary>
    public async Task NotifyFlagCreated(string flagKey)
    {
        await Clients.All.SendAsync("FlagCreated", flagKey);
    }

    /// <summary>
    /// Notifies clients about flag deletion
    /// </summary>
    public async Task NotifyFlagDeleted(string flagKey)
    {
        await Clients.All.SendAsync("FlagDeleted", flagKey);
    }

    /// <summary>
    /// Subscribes to a specific flag
    /// </summary>
    public async Task SubscribeToFlag(string flagKey)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"flag-{flagKey}");
    }

    /// <summary>
    /// Unsubscribes from a specific flag
    /// </summary>
    public async Task UnsubscribeFromFlag(string flagKey)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"flag-{flagKey}");
    }
}
