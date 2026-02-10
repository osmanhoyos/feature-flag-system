using UnoSquare.FeatureFlagSystem.Domain.Enums;
using UnoSquare.FeatureFlagSystem.SharedKernel.Returns;

namespace UnoSquare.FeatureFlagSystem.Domain.Entities;

/// <summary>
/// Represents a feature flag entity
/// </summary>
public class FeatureFlag
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Display name of the feature flag
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Unique key used for evaluation
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// Description of the feature flag
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Type of feature flag (Boolean, Percentage, UserSegment)
    /// </summary>
    public FlagType Type { get; set; }

    /// <summary>
    /// User who created the flag
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// Creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Soft delete timestamp
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Environment-specific settings
    /// </summary>
    public ICollection<FlagEnvironmentSetting> EnvironmentSettings { get; set; } = new List<FlagEnvironmentSetting>();

    /// <summary>
    /// Associated tags
    /// </summary>
    public ICollection<FeatureFlagTag> Tags { get; set; } = new List<FeatureFlagTag>();

    /// <summary>
    /// Change history
    /// </summary>
    public ICollection<FeatureFlagHistory> History { get; set; } = new List<FeatureFlagHistory>();

    public static Result<FeatureFlag> Create(Operations.Create command)
    {
        var now = DateTime.UtcNow;
        var featureFlag = new FeatureFlag
        {
            Id = Guid.NewGuid(),
            Name = command.Name,
            Key = command.Key,
            Description = command.Description,
            Type = command.Type,
            CreatedBy = command.CreatedBy,
            CreatedAt = now,
            UpdatedAt = now
        };

        return Result.Success(featureFlag);
    }

    public Result<FeatureFlag> Update(Operations.Update command)
    {
        Name = command.Name;
        Key = command.Key;
        Description = command.Description;
        Type = command.Type;
        UpdatedAt = DateTime.UtcNow;

        return Result.Success(this);
    }

    public Result<FeatureFlag> Delete(string deletedBy)
    {
        if (DeletedAt.HasValue)
        {
            return Result.Failure<FeatureFlag>(new Error(
                Code: "FeatureFlag.AlreadyDeleted",
                Message: "Feature flag is already deleted"));
        }

        DeletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        return Result.Success(this);
    }

    public static class Operations
    {
        public sealed record Create(
            string Name,
            string Key,
            string? Description,
            FlagType Type,
            string CreatedBy
        );

        public sealed record Update(
            string Name,
            string Key,
            string? Description,
            FlagType Type,
            string CreatedBy
        );
    }
}
