using MediatR;
using Microsoft.AspNetCore.Mvc;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.EnvironmentSettings.CreateOrUpdate;

namespace UnoSquare.FeatureFlagSystem.Api.Endpoints.FlagSettings;

public class CreateOrUpdateFlagSetting : IEndpoint
{
    public sealed record Request(
        bool IsEnabled,
        int RolloutPercentage,
        List<string>? TargetedUserIds,
        List<string>? TargetedEmails
    );

    public sealed record Response(Guid Id);

    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/flags/{flagId}/environments/{environmentId}/settings",
            async (
                [FromRoute] Guid flagId,
                [FromRoute] Guid environmentId,
                [FromBody] Request request,
                [FromServices] ISender sender,
                CancellationToken cancellationToken) =>
            {
                var command = new CreateOrUpdateCommand(
                    FeatureFlagId: flagId,
                    EnvironmentId: environmentId,
                    IsEnabled: request.IsEnabled,
                    RolloutPercentage: request.RolloutPercentage,
                    TargetedUserIds: request.TargetedUserIds,
                    TargetedEmails: request.TargetedEmails
                );

                var result = await sender.Send(command, cancellationToken);

                if (result.IsFailure)
                {
                    return Results.BadRequest(new ErrorResponse(result.Error.Message));
                }

                return Results.Ok(new Response(result.Value));
            })
            .WithName("CreateOrUpdateFlagSetting")
            .WithTags("FlagSettings")
            .WithOpenApi(operation =>
            {
                operation.Summary = "Create or update environment setting for a flag";
                operation.Description = "Creates or updates the environment-specific configuration for a feature flag";
                return operation;
            })
            .Produces<Response>(200)
            .Produces<ErrorResponse>(400);
    }
}
