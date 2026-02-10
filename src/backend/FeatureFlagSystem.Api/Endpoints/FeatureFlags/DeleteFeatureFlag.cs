using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Delete;

namespace UnoSquare.FeatureFlagSystem.Api.Endpoints.FeatureFlags;

public class DeleteFeatureFlag : IEndpoint
{
    public sealed record Request(string DeletedBy);

    public sealed record Response(bool Success);

    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/featureflags/{id:guid}", HandleAsync)
            .WithName("DeleteFeatureFlag")
            .WithTags("Feature Flags")
            .WithSummary("Deletes a feature flag (soft delete)")
            .WithDescription("Marks a feature flag as deleted without physically removing it from the database")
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
        var logger = loggerFactory.CreateLogger(nameof(DeleteFeatureFlag));
        
        try
        {
            var command = new DeleteCommand(
                Id: id,
                DeletedBy: request.DeletedBy
            );

            var result = await sender.Send(command, cancellationToken);

            if (result.IsFailure)
            {
                if (result.Error.Code == "FeatureFlag.NotFound")
                {
                    return TypedResults.NotFound(new ErrorResponse(result.Error.Message));
                }

                logger.LogWarning("Failed to delete feature flag: {Error}", result.Error);
                return TypedResults.BadRequest(new ErrorResponse(result.Error.Message));
            }

            return TypedResults.Ok(new Response(true));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting feature flag");
            return TypedResults.Problem(
                title: "Error deleting feature flag",
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}
