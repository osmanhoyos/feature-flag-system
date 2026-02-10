using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlagHistory.GetByFlag;

namespace UnoSquare.FeatureFlagSystem.Api.Endpoints.History;

public class GetFlagHistory : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/flags/{flagId:guid}/history", HandleAsync)
            .WithName("GetFlagHistory")
            .WithTags("Feature Flags")
            .WithSummary("Gets change history for a feature flag")
            .Produces<List<HistoryDto>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .WithOpenApi();
    }

    private static async Task<Results<Ok<List<HistoryDto>>, ProblemHttpResult>> HandleAsync(
        Guid flagId,
        [FromServices] ISender sender,
        [FromServices] ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        var logger = loggerFactory.CreateLogger(nameof(GetFlagHistory));

        try
        {
            var query = new GetByFlagQuery(flagId);
            var history = await sender.Send(query, cancellationToken);

            return TypedResults.Ok(history);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving flag history for flag {FlagId}", flagId);
            return TypedResults.Problem(
                title: "An error occurred while retrieving flag history",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }
}