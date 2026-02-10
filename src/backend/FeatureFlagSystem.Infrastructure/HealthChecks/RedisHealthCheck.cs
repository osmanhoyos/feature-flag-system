using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.HealthChecks;

/// <summary>
/// Health check for Redis connection
/// </summary>
public class RedisHealthCheck : IHealthCheck
{
    private readonly IConnectionMultiplexer _redis;

    public RedisHealthCheck(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var database = _redis.GetDatabase();
            
            var pingTime = await database.PingAsync();
            
            if (pingTime.TotalMilliseconds > 1000)
            {
                return HealthCheckResult.Degraded(
                    $"Redis is slow: {pingTime.TotalMilliseconds}ms",
                    data: new Dictionary<string, object>
                    {
                        { "ping_ms", pingTime.TotalMilliseconds },
                        { "status", "degraded" }
                    });
            }

            var testKey = $"healthcheck:{Guid.NewGuid()}";
            var testValue = "test";
            
            await database.StringSetAsync(testKey, testValue, TimeSpan.FromSeconds(5));
            var retrievedValue = await database.StringGetAsync(testKey);
            await database.KeyDeleteAsync(testKey);

            if (retrievedValue != testValue)
            {
                return HealthCheckResult.Unhealthy(
                    "Redis read/write test failed",
                    data: new Dictionary<string, object>
                    {
                        { "ping_ms", pingTime.TotalMilliseconds },
                        { "status", "unhealthy" }
                    });
            }

            return HealthCheckResult.Healthy(
                "Redis is healthy",
                data: new Dictionary<string, object>
                {
                    { "ping_ms", pingTime.TotalMilliseconds },
                    { "status", "healthy" },
                    { "connected", _redis.IsConnected }
                });
        }
        catch (RedisConnectionException ex)
        {
            return HealthCheckResult.Unhealthy(
                "Redis connection failed",
                exception: ex,
                data: new Dictionary<string, object>
                {
                    { "status", "connection_failed" }
                });
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(
                "Redis health check failed",
                exception: ex,
                data: new Dictionary<string, object>
                {
                    { "status", "check_failed" }
                });
        }
    }
}
