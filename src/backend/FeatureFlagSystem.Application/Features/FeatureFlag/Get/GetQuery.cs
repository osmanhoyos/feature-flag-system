using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Domain.Enums;
using UnoSquare.FeatureFlagSystem.SharedKernel.Messaging.Contracts;
using UnoSquare.FeatureFlagSystem.SharedKernel.Models;
using UnoSquare.FeatureFlagSystem.SharedKernel.Returns;

namespace UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Get;

public sealed record GetQuery(
    int Page = 1,
    int PageSize = 100,
    Guid? EnvironmentId = null
) : IQuery<PagedResponse<GetResponse>>;

public sealed record GetResponse(
    Guid Id,
    string Name,
    string Key,
    string? Description,
    FlagType Type,
    string CreatedBy,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

internal sealed class GetQueryHandler : IQueryHandler<GetQuery, PagedResponse<GetResponse>>
{
    private readonly IUnitOfWork _db;

    public GetQueryHandler(IUnitOfWork db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public async Task<Result<PagedResponse<GetResponse>>> Handle(GetQuery request, CancellationToken cancellationToken)
    {
        // Note: Environment filtering will be implemented when FlagEnvironmentSetting entity is available
        // For now, we get all feature flags paginated
        
        var totalCount = await _db.FeatureFlags.CountAsync(cancellationToken);
        var pagedFlags = await _db.FeatureFlags.GetPagedAsync(
            request.Page,
            request.PageSize,
            cancellationToken);

        var items = pagedFlags.Select(x => new GetResponse(
            Id: x.Id,
            Name: x.Name,
            Key: x.Key,
            Description: x.Description,
            Type: x.Type,
            CreatedBy: x.CreatedBy,
            CreatedAt: x.CreatedAt,
            UpdatedAt: x.UpdatedAt
        )).ToList();

        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        return new PagedResponse<GetResponse>(
            Items: items,
            TotalCount: totalCount,
            Page: request.Page,
            PageSize: request.PageSize,
            TotalPages: totalPages);
    }
}
