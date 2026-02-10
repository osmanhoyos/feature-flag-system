namespace UnoSquare.FeatureFlagSystem.Application.Contracts;

/// <summary>
/// Service for evaluating feature flags
/// </summary>
public interface IFeatureFlagEvaluator
{
    /// <summary>
    /// Evaluates if a feature flag is enabled for a specific user in an environment
    /// </summary>
    Task<bool> EvaluateAsync(
        string flagKey,
        string environmentKey,
        string? userId = null,
        string? email = null,
        CancellationToken cancellationToken = default);
}
