using UnoSquare.FeatureFlagSystem.SharedKernel.Returns;

namespace UnoSquare.FeatureFlagSystem.Domain.Entities;

/// <summary>
/// Represents environment-specific settings for a feature flag
/// </summary>
public class FlagEnvironmentSetting
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Feature flag reference
    /// </summary>
    public Guid FeatureFlagId { get; set; }

    /// <summary>
    /// Environment reference
    /// </summary>
    public Guid EnvironmentId { get; set; }

    /// <summary>
    /// Is enabled in this environment
    /// </summary>
    public bool IsEnabled { get; set; }

    /// <summary>
    /// Rollout percentage (0-100) for gradual rollout
    /// </summary>
    public int RolloutPercentage { get; set; }

    /// <summary>
    /// Targeted user IDs (JSON array)
    /// </summary>
    public string? TargetedUserIds { get; set; }

    /// <summary>
    /// Targeted emails (JSON array)
    /// </summary>
    public string? TargetedEmails { get; set; }

    /// <summary>
    /// Creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Navigation properties
    /// </summary>
    public FeatureFlag FeatureFlag { get; set; } = null!;
    public Environment Environment { get; set; } = null!;

    public static Result<FlagEnvironmentSetting> Create(Operations.Create command)
    {
        var now = DateTime.UtcNow;
        var setting = new FlagEnvironmentSetting
        {
            Id = Guid.NewGuid(),
            FeatureFlagId = command.FeatureFlagId,
            EnvironmentId = command.EnvironmentId,
            IsEnabled = command.IsEnabled,
            RolloutPercentage = command.RolloutPercentage,
            TargetedUserIds = command.TargetedUserIds,
            TargetedEmails = command.TargetedEmails,
            CreatedAt = now,
            UpdatedAt = now
        };

        return Result.Success(setting);
    }

    public Result<FlagEnvironmentSetting> Update(Operations.Update command)
    {
        IsEnabled = command.IsEnabled;
        RolloutPercentage = command.RolloutPercentage;
        TargetedUserIds = command.TargetedUserIds;
        TargetedEmails = command.TargetedEmails;
        UpdatedAt = DateTime.UtcNow;

        return Result.Success(this);
    }

    public static class Operations
    {
        public sealed record Create(
            Guid FeatureFlagId,
            Guid EnvironmentId,
            bool IsEnabled,
            int RolloutPercentage,
            string? TargetedUserIds,
            string? TargetedEmails
        );

        public sealed record Update(
            bool IsEnabled,
            int RolloutPercentage,
            string? TargetedUserIds,
            string? TargetedEmails
        );
    }
}
