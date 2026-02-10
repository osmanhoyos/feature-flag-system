using Microsoft.EntityFrameworkCore;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.Persistence.Repositories;

public class EnvironmentRepository : Repository<Domain.Entities.Environment>
{
    private readonly FeatureFlagDbContext _context;

    public EnvironmentRepository(FeatureFlagDbContext context) : base(context)
    {
        _context = context;
    }

    public new async Task<IReadOnlyList<Domain.Entities.Environment>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        return await _context.Environments
            .AsNoTracking()
            .OrderBy(e => e.DisplayOrder)
            .ThenBy(e => e.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }
}
