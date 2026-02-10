using MediatR;
using Microsoft.AspNetCore.Mvc;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.EnvironmentSettings.GetByFlag;

namespace UnoSquare.FeatureFlagSystem.Api.Endpoints.FlagSettings;

public class GetSettingsByFlag : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/flags/{flagId}/environments",
            async (
                [FromRoute] Guid flagId,
                [FromServices] ISender sender,
                CancellationToken cancellationToken) =>
            {
                var query = new GetByFlagQuery(flagId);
                var result = await sender.Send(query, cancellationToken);

                if (result.IsFailure)
                {
                    return Results.BadRequest(new ErrorResponse(result.Error.Message));
                }

                return Results.Ok(result.Value);
            })
            .WithName("GetSettingsByFlag")
            .WithTags("FlagSettings")
            .WithOpenApi(operation =>
            {
                operation.Summary = "Get all environment settings for a flag";
                operation.Description = "Returns all environment configurations for a specific feature flag";
                return operation;
            })
            .Produces<List<EnvironmentSettingDto>>(200)
            .Produces<ErrorResponse>(400);
    }
}
