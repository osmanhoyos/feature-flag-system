using UnoSquare.FeatureFlagSystem.Application.Contracts;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Infrastructure;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Domain.Services;
using UnoSquare.FeatureFlagSystem.SharedKernel.Utilities;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.Evaluation;

/// <summary>
/// Infrastructure service that adds caching and data access to domain evaluation logic
/// </summary>
public class FeatureFlagEvaluator : IFeatureFlagEvaluator
{
    private readonly IUnitOfWork _db;
    private readonly ICacheService _cache;
    private readonly IFeatureFlagEvaluationService _evaluationService;

    public FeatureFlagEvaluator(
        IUnitOfWork db,
        ICacheService cache,
        IFeatureFlagEvaluationService evaluationService)
    {
        _db = db;
        _cache = cache;
        _evaluationService = evaluationService;
    }

    public async Task<bool> EvaluateAsync(
        string flagKey,
        string environmentKey,
        string? userId = null,
        string? email = null,
        CancellationToken cancellationToken = default)
    {
        // Try cache first
        var cacheKey = $"flag:{flagKey}:{environmentKey}";
        var cachedSetting = await _cache.GetAsync<CachedFlagSetting>(cacheKey, cancellationToken);

        if (cachedSetting == null)
        {
            // Load from DB
            var settings = await _db.FlagEnvironmentSettings.GetByFlagKeyAndEnvironmentAsync(
                flagKey,
                environmentKey,
                cancellationToken);

            var setting = settings.FirstOrDefault();
            if (setting == null)
                return false;

            cachedSetting = new CachedFlagSetting
            {
                IsEnabled = setting.IsEnabled,
                RolloutPercentage = setting.RolloutPercentage,
                TargetedUserIds = JsonHelper.ParseJsonArrayOrEmpty(setting.TargetedUserIds),
                TargetedEmails = JsonHelper.ParseJsonArrayOrEmpty(setting.TargetedEmails)
            };

            await _cache.SetAsync(cacheKey, cachedSetting, TimeSpan.FromMinutes(5), cancellationToken);
        }

        // Delegate to domain service for evaluation logic
        return _evaluationService.Evaluate(
            cachedSetting.IsEnabled,
            cachedSetting.RolloutPercentage,
            cachedSetting.TargetedUserIds,
            cachedSetting.TargetedEmails,
            flagKey,
            userId,
            email);
    }

    private class CachedFlagSetting
    {
        public bool IsEnabled { get; set; }
        public int RolloutPercentage { get; set; }
        public List<string> TargetedUserIds { get; set; } = new();
        public List<string> TargetedEmails { get; set; } = new();
    }
}
