using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.SharedKernel.Messaging.Contracts;
using UnoSquare.FeatureFlagSystem.SharedKernel.Models;
using UnoSquare.FeatureFlagSystem.SharedKernel.Returns;

namespace UnoSquare.FeatureFlagSystem.Application.Features.Environment.Get;

public sealed record GetQuery(int Page = 1, int PageSize = 100) : IQuery<PagedResponse<GetResponse>>;

public sealed record GetResponse(Guid Id, string Name, string Key, string? Description, bool IsActive, int DisplayOrder);

internal sealed class GetQueryHandler : IQueryHandler<GetQuery, PagedResponse<GetResponse>>
{
    private readonly IUnitOfWork _db;

    public GetQueryHandler(IUnitOfWork db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public async Task<Result<PagedResponse<GetResponse>>> Handle(GetQuery request, CancellationToken cancellationToken)
    {       
        var totalCount = await _db.Environments.CountAsync(cancellationToken);
        
        var environmentsFromDb = await _db.Environments.GetPagedAsync(
            request.Page,
            request.PageSize,
            cancellationToken);

        var items = environmentsFromDb.Select(x => new GetResponse
        (
            Id: x.Id,
            Name: x.Name,
            Key: x.Key,
            Description: x.Description,
            IsActive: x.IsActive,
            DisplayOrder: x.DisplayOrder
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
