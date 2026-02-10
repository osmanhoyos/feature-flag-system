using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Update;
using UnoSquare.FeatureFlagSystem.Domain.Enums;

namespace UnoSquare.FeatureFlagSystem.Api.Endpoints.FeatureFlags;

public class UpdateFeatureFlag : IEndpoint
{
    /// <summary>
    /// Endpoint to update an existing feature flag
    /// </summary>
    public sealed record Request(
        string Name,
        string Key,
        string? Description,
        FlagType Type,
        string UpdatedBy
    );

    public sealed record Response(bool Success);

    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/featureflags/{id:guid}", HandleAsync)
            .WithName("UpdateFeatureFlag")
            .WithTags("Feature Flags")
            .WithSummary("Updates an existing feature flag")
            .WithDescription("Updates a feature flag with the provided information")
            .Produces<Response>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .WithOpenApi();
    }

    private static async Task<Results<Ok<Response>, BadRequest<ErrorResponse>, NotFound<ErrorResponse>, ProblemHttpResult>> HandleAsync(
        Guid id,
        [FromBody] Request request,
        [FromServices] ISender sender,
        [FromServices] ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        var logger = loggerFactory.CreateLogger(nameof(UpdateFeatureFlag));
        
        try
        {
            var command = new UpdateCommand(
                Id: id,
                Name: request.Name,
                Key: request.Key,
                Description: request.Description,
                Type: request.Type,
                UpdatedBy: request.UpdatedBy
            );

            var result = await sender.Send(command, cancellationToken);

            if (result.IsFailure)
            {
                if (result.Error.Code == "FeatureFlag.NotFound")
                {
                    return TypedResults.NotFound(new ErrorResponse(result.Error.Message));
                }

                logger.LogWarning("Failed to update feature flag: {Error}", result.Error);
                return TypedResults.BadRequest(new ErrorResponse(result.Error.Message));
            }

            return TypedResults.Ok(new Response(true));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating feature flag");
            return TypedResults.Problem(
                title: "Error updating feature flag",
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}
