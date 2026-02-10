using MediatR;
using Microsoft.AspNetCore.Mvc;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.EnvironmentSettings.Delete;

namespace UnoSquare.FeatureFlagSystem.Api.Endpoints.FlagSettings;

public class DeleteFlagSetting : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/flags/{flagId}/environments/{environmentId}/settings",
            async (
                [FromRoute] Guid flagId,
                [FromRoute] Guid environmentId,
                [FromServices] ISender sender,
                CancellationToken cancellationToken) =>
            {
                var command = new DeleteCommand(
                    FeatureFlagId: flagId,
                    EnvironmentId: environmentId
                );

                var result = await sender.Send(command, cancellationToken);

                if (result.IsFailure)
                {
                    return Results.NotFound(new ErrorResponse(result.Error.Message));
                }

                return Results.NoContent();
            })
            .WithName("DeleteFlagSetting")
            .WithTags("FlagSettings")
            .WithOpenApi(operation =>
            {
                operation.Summary = "Delete environment setting for a flag";
                operation.Description = "Removes the environment-specific configuration for a feature flag";
                return operation;
            })
            .Produces(204)
            .Produces<ErrorResponse>(404);
    }
}
