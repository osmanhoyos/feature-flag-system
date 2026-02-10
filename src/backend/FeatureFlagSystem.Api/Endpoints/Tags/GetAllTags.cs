using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UnoSquare.FeatureFlagSystem.Application.Features.Tag.Get;
using UnoSquare.FeatureFlagSystem.SharedKernel.Models;

namespace UnoSquare.FeatureFlagSystem.Api.Endpoints.Tags;

public class GetAllTags : IEndpoint
{
    public sealed record Request(
        int Page = 1,
        int PageSize = 100
    );

    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/tags", HandleAsync)
            .WithName("GetAllTags")
            .WithTags("Tags")
            .WithSummary("Gets all tags with pagination")
            .WithDescription("Retrieves a paginated list of tags")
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
        var logger = loggerFactory.CreateLogger(nameof(GetAllTags));
        
        try
        {
            var query = new GetQuery(request.Page, request.PageSize);
            var result = await sender.Send(query, cancellationToken);

            if (result.IsFailure)
            {
                logger.LogError("Error fetching tags: {Error}", result.Error);
                return TypedResults.Problem(
                    title: "Error fetching tags",
                    statusCode: StatusCodes.Status500InternalServerError);
            }

            return TypedResults.Ok(result.Value);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching tags");
            return TypedResults.Problem(
                title: "Error fetching tags",
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}
