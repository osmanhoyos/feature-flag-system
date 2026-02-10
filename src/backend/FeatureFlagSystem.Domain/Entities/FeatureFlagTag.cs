namespace UnoSquare.FeatureFlagSystem.Domain.Entities;

/// <summary>
/// Many-to-many relationship between flags and tags
/// </summary>
public class FeatureFlagTag
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Feature flag identifier
    /// </summary>
    public Guid FlagId { get; set; }

    /// <summary>
    /// Tag identifier
    /// </summary>
    public Guid TagId { get; set; }

    /// <summary>
    /// Creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Navigation property to feature flag
    /// </summary>
    public FeatureFlag FeatureFlag { get; set; } = null!;

    /// <summary>
    /// Navigation property to tag
    /// </summary>
    public Tag Tag { get; set; } = null!;
}
