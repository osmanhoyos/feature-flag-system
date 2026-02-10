namespace UnoSquare.FeatureFlagSystem.Domain.Entities;

/// <summary>
/// Represents an environment (Development, Staging, Production, etc.)
/// </summary>
public class Environment
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Display name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Unique key
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// Description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Whether the environment is active
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Display order
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Flag settings for this environment
    /// </summary>
    //public ICollection<FlagEnvironmentSetting> FlagSettings { get; set; } = new List<FlagEnvironmentSetting>();
}
