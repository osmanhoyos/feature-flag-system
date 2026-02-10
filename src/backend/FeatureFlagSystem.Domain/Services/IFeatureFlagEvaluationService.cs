namespace UnoSquare.FeatureFlagSystem.Domain.Services;

/// <summary>
/// Domain service for evaluating feature flags (pure business logic)
/// </summary>
public interface IFeatureFlagEvaluationService
{
    /// <summary>
    /// Evaluates if a feature flag is enabled based on settings and user context
    /// </summary>
    bool Evaluate(
        bool isEnabled,
        int rolloutPercentage,
        List<string> targetedUserIds,
        List<string> targetedEmails,
        string flagKey,
        string? userId = null,
        string? email = null);
}
