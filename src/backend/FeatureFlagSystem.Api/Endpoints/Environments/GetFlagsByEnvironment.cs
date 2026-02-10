using MediatR;
using Microsoft.AspNetCore.Mvc;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.EnvironmentSettings.GetByEnvironment;

namespace UnoSquare.FeatureFlagSystem.Api.Endpoints.Environments;

public class GetFlagsByEnvironment : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/environments/{environment}/flags",
            async (
                [FromRoute] string environment,
                [FromServices] ISender sender,
                CancellationToken cancellationToken) =>
            {
                var query = new GetByEnvironmentQuery(environment);
                var result = await sender.Send(query, cancellationToken);

                if (result.IsFailure)
                {
                    return Results.NotFound(new ErrorResponse(result.Error.Message));
                }

                return Results.Ok(result.Value);
            })
            .WithName("GetFlagsByEnvironment")
            .WithTags("Environments")
            .WithOpenApi(operation =>
            {
                operation.Summary = "Get all feature flags for an environment";
                operation.Description = "Returns all feature flags with their settings for the specified environment";
                return operation;
            })
            .Produces<List<FlagWithSettingDto>>(200)
            .Produces<ErrorResponse>(404);
    }
}
