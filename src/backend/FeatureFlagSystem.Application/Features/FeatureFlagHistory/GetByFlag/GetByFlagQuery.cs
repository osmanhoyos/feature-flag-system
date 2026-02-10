using MediatR;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;

namespace UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlagHistory.GetByFlag;

public record GetByFlagQuery(Guid FlagId) : IRequest<List<HistoryDto>>;

public record HistoryDto(
    Guid Id,
    Guid FeatureFlagId,
    string ChangeType,
    string? PropertyName,
    string? OldValue,
    string? NewValue,
    string ChangedBy,
    DateTime ChangedAt,
    string? Details
);

public class GetByFlagQueryHandler : IRequestHandler<GetByFlagQuery, List<HistoryDto>>
{
    private readonly IUnitOfWork _db;

    public GetByFlagQueryHandler(IUnitOfWork db)
    {
        _db = db;
    }

    public async Task<List<HistoryDto>> Handle(GetByFlagQuery request, CancellationToken cancellationToken)
    {
        var history = await _db.FlagHistories.GetByFlagIdAsync(request.FlagId, cancellationToken);

        return history.Select(h => new HistoryDto(
            h.Id,
            h.FeatureFlagId,
            h.ChangeType,
            h.PropertyName,
            h.OldValue,
            h.NewValue,
            h.ChangedBy,
            h.ChangedAt,
            h.Details
        )).ToList();
    }
}
