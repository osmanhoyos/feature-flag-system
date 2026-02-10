using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;

namespace UnoSquare.FeatureFlagSystem.Api.Endpoints.AuditLogs;

public class GetAuditLogsByEntity : IEndpoint
{
    public sealed record Response(
        Guid Id,
        string EntityType,
        Guid EntityId,
        string Action,
        string UserName,
        DateTime Timestamp,
        string? Changes
    );

    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/audit-logs/entity/{entityId:guid}", HandleAsync)
            .WithName("GetAuditLogsByEntity")
            .WithTags("Audit Logs")
            .WithSummary("Gets audit logs for a specific entity")
            .Produces<List<Response>>(StatusCodes.Status200OK)
            .WithOpenApi();
    }

    private static async Task<Ok<List<Response>>> HandleAsync(
        Guid entityId,
        [FromServices] IUnitOfWork db,
        CancellationToken cancellationToken)
    {
        var logs = await db.AuditLogs.GetByEntityAsync(entityId, cancellationToken);

        var response = logs.Select(log => new Response(
            log.Id,
            log.EntityType,
            log.EntityId,
            log.Action,
            log.UserName,
            log.Timestamp,
            log.Changes
        )).ToList();

        return TypedResults.Ok(response);
    }
}