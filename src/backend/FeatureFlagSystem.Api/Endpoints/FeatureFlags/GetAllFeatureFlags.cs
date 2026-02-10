using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Get;
using UnoSquare.FeatureFlagSystem.SharedKernel.Models;

namespace UnoSquare.FeatureFlagSystem.Api.Endpoints.FeatureFlags;

public class GetAllFeatureFlags : IEndpoint
{
    /// <summary>
    /// Endpoint to get all feature flags with pagination
    /// </summary>
    public sealed record Request(
        int Page = 1,
        int PageSize = 100,
        Guid? EnvironmentId = null
    );

    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/featureflags", HandleAsync)
            .WithName("GetAllFeatureFlags")
            .WithTags("Feature Flags")
            .WithSummary("Gets all feature flags with pagination")
            .WithDescription("Retrieves a paginated list of feature flags with optional environment filtering")
            .Produces<PagedResponse<GetResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .WithOpenApi();
    }

    private static async Task<Results<Ok<PagedResponse<GetResponse>>, ProblemHttpResult>> HandleAsync(
        [AsParameters] Request request,
        [FromServices] ISender sender,
        [FromServices] ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        var logger = loggerFactory.CreateLogger(nameof(GetAllFeatureFlags));
        
        try
        {
            var query = new GetQuery(request.Page, request.PageSize, request.EnvironmentId);
            var result = await sender.Send(query, cancellationToken);

            if (result.IsFailure)
            {
                logger.LogError("Error fetching feature flags: {Error}", result.Error);
                return TypedResults.Problem(
                    title: "Error fetching feature flags",
                    statusCode: StatusCodes.Status500InternalServerError);
            }

            return TypedResults.Ok(result.Value);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching feature flags");
            return TypedResults.Problem(
                title: "Error fetching feature flags",
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}
