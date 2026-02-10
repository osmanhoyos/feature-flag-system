using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace UnoSquare.FeatureFlagSystem.Api.Endpoints.Health;

public class ReadinessCheckEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready")
        })
        .WithName("ReadinessCheck")
        .WithTags("Health")
        .WithOpenApi();
    }
}
