using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Create;
using UnoSquare.FeatureFlagSystem.Domain.Enums;

namespace UnoSquare.FeatureFlagSystem.Api.Endpoints.FeatureFlags;

/// <summary>
/// Endpoint to create a new feature flag
/// </summary>
public class CreateFeatureFlag : IEndpoint
{
    public sealed record Request(
        string Name,
        string Key,
        string? Description,
        FlagType Type,
        string CreatedBy
    );

    public sealed record Response(Guid Id);

    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/featureflags", HandleAsync)
            .WithName("CreateFeatureFlag")
            .WithTags("Feature Flags")
            .WithSummary("Creates a new feature flag")
            .WithDescription("Creates a new feature flag with the provided information")
            .Produces<Response>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .WithOpenApi();
    }

    private static async Task<Results<Created<Response>, BadRequest<ErrorResponse>, ProblemHttpResult>> HandleAsync(
        [FromBody] Request request,
        [FromServices] ISender sender,
        [FromServices] ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        var logger = loggerFactory.CreateLogger(nameof(CreateFeatureFlag));
        
        try
        {
            var command = new CreateCommand(
                Name: request.Name,
                Key: request.Key,
                Description: request.Description,
                Type: request.Type,
                CreatedBy: request.CreatedBy
            );

            var result = await sender.Send(command, cancellationToken);

            if (result.IsFailure)
            {
                logger.LogWarning("Failed to create feature flag: {Error}", result.Error);
                return TypedResults.BadRequest(new ErrorResponse(result.Error.Message));
            }

            var response = new Response(result.Value);
            return TypedResults.Created($"/api/v1/featureflags/{result.Value}", response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating feature flag");
            return TypedResults.Problem(
                title: "Error creating feature flag",
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}
