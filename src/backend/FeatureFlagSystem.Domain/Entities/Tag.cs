namespace UnoSquare.FeatureFlagSystem.Domain.Entities;

/// <summary>
/// Represents a tag for organizing flags
/// </summary>
public class Tag
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Tag name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Tag color for UI
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// Associated flags
    /// </summary>
    public ICollection<FeatureFlagTag> FlagTags { get; set; } = new List<FeatureFlagTag>();
}
