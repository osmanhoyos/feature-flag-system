namespace UnoSquare.FeatureFlagSystem.Domain.Entities;

/// <summary>
/// Stores historical changes to feature flags
/// </summary>
public class FeatureFlagHistory
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Feature flag identifier
    /// </summary>
    public Guid FeatureFlagId { get; set; }

    /// <summary>
    /// Type of change
    /// </summary>
    public string ChangeType { get; set; } = string.Empty;

    /// <summary>
    /// Property that was changed
    /// </summary>
    public string? PropertyName { get; set; }

    /// <summary>
    /// Old value
    /// </summary>
    public string? OldValue { get; set; }

    /// <summary>
    /// New value
    /// </summary>
    public string? NewValue { get; set; }

    /// <summary>
    /// User who made the change
    /// </summary>
    public string ChangedBy { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp of the change
    /// </summary>
    public DateTime ChangedAt { get; set; }

    /// <summary>
    /// Additional details
    /// </summary>
    public string? Details { get; set; }

    /// <summary>
    /// Navigation property to feature flag
    /// </summary>
    public FeatureFlag FeatureFlag { get; set; } = null!;
}
