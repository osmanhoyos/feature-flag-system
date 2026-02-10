using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace UnoSquare.FeatureFlagSystem.Api.Endpoints.Health;

public class LivenessCheckEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false
        })
        .WithName("LivenessCheck")
        .WithTags("Health")
        .WithOpenApi();
    }
}
