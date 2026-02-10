using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UnoSquare.FeatureFlagSystem.Application.Features.Environment.Get;
using UnoSquare.FeatureFlagSystem.SharedKernel.Models;

namespace UnoSquare.FeatureFlagSystem.Api.Endpoints.Environments;

public class GetAllEnvironments : IEndpoint
{
    public sealed record Request(
        int Page = 1,
        int PageSize = 100
    );

    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/environments", HandleAsync)
            .WithName("GetAllEnvironments")
            .WithTags("Environments")
            .WithSummary("Gets all environments with pagination")
            .WithDescription("Retrieves a paginated list of environments")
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
        var logger = loggerFactory.CreateLogger(nameof(GetAllEnvironments));
        
        try
        {
            var query = new GetQuery(request.Page, request.PageSize);
            var result = await sender.Send(query, cancellationToken);

            if (result.IsFailure)
            {
                logger.LogError("Error fetching environments: {Error}", result.Error);
                return TypedResults.Problem(
                    title: "Error fetching environments",
                    statusCode: StatusCodes.Status500InternalServerError);
            }

            return TypedResults.Ok(result.Value);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching environments");
            return TypedResults.Problem(
                title: "Error fetching environments",
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}
