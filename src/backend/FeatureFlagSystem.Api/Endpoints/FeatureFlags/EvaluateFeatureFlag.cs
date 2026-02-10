using Microsoft.AspNetCore.Mvc;
using UnoSquare.FeatureFlagSystem.Api.Endpoints;
using UnoSquare.FeatureFlagSystem.Application.Contracts;

namespace UnoSquare.FeatureFlagSystem.Api.Endpoints.FeatureFlags;

public class EvaluateFeatureFlag : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/flags/evaluate/{flagKey}",
            async (
                [FromRoute] string flagKey,
                [FromQuery] string environment,
                [FromQuery] string? userId,
                [FromQuery] string? email,
                [FromServices] IFeatureFlagEvaluator evaluator,
                CancellationToken cancellationToken) =>
            {
                var isEnabled = await evaluator.EvaluateAsync(
                    flagKey,
                    environment,
                    userId,
                    email,
                    cancellationToken);

                return Results.Ok(new EvaluationResponse
                {
                    FlagKey = flagKey,
                    Environment = environment,
                    Enabled = isEnabled,
                    UserId = userId,
                    Email = email,
                    EvaluatedAt = DateTime.UtcNow
                });
            })
            .WithName("EvaluateFeatureFlag")
            .WithTags("FeatureFlags")
            .WithOpenApi(operation =>
            {
                operation.Summary = "Evaluates a feature flag for a user";
                operation.Description = "Returns whether a feature flag is enabled for specific user in an environment";
                return operation;
            })
            .Produces<EvaluationResponse>(200)
            .Produces<ErrorResponse>(404);
    }

    public record EvaluationResponse
    {
        public string FlagKey { get; init; } = string.Empty;
        public string Environment { get; init; } = string.Empty;
        public bool Enabled { get; init; }
        public string? UserId { get; init; }
        public string? Email { get; init; }
        public DateTime EvaluatedAt { get; init; }
    }
}
