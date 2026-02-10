namespace UnoSquare.FeatureFlagSystem.Domain.Entities;

/// <summary>
/// Audit log for tracking all operations
/// </summary>
public class AuditLog
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Entity type that was modified
    /// </summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>
    /// Entity identifier
    /// </summary>
    public Guid EntityId { get; set; }

    /// <summary>
    /// Action performed (Create, Update, Delete, Evaluate)
    /// </summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// User ID who performed the action
    /// </summary>
    public string? UserId { get; set; }

    /// <summary>
    /// User name who performed the action
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp of the action
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Changes made (JSON)
    /// </summary>
    public string? Changes { get; set; }

    /// <summary>
    /// IP address of the client
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// User agent
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// Environment key related to the action
    /// </summary>
    public string? EnvironmentKey { get; set; }

    /// <summary>
    /// Correlation ID for tracking
    /// </summary>
    public Guid? CorrelationId { get; set; }
}
