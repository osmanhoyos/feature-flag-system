using System.Security.Cryptography;
using System.Text;

namespace UnoSquare.FeatureFlagSystem.Domain.Services;

/// <summary>
/// Domain service with pure business logic for feature flag evaluation
/// </summary>
public class FeatureFlagEvaluationService : IFeatureFlagEvaluationService
{
    public bool Evaluate(
        bool isEnabled,
        int rolloutPercentage,
        List<string> targetedUserIds,
        List<string> targetedEmails,
        string flagKey,
        string? userId = null,
        string? email = null)
    {
        // 1. If globally disabled, return false
        if (!isEnabled)
        {
            return false;
        }

        // 2. Check user ID targeting (highest priority)
        if (!string.IsNullOrEmpty(userId) && targetedUserIds.Contains(userId))
        {
            return true;
        }

        // 3. Check email targeting (second priority)
        if (!string.IsNullOrEmpty(email) && targetedEmails.Contains(email))
        {
            return true;
        }

        // 4. Check rollout percentage with consistent hashing (requires userId)
        if (rolloutPercentage > 0 && !string.IsNullOrEmpty(userId))
        {
            var hash = GetConsistentHash(userId, flagKey);
            return hash < rolloutPercentage;
        }

        // 5. Default behavior: full rollout
        return rolloutPercentage == 100;
    }

    private int GetConsistentHash(string userId, string flagKey)
    {
        var input = $"{userId}:{flagKey}";
        var bytes = Encoding.UTF8.GetBytes(input);
        var hash = MD5.HashData(bytes);
        var value = BitConverter.ToUInt32(hash, 0);
        return (int)(value % 100);
    }
}
