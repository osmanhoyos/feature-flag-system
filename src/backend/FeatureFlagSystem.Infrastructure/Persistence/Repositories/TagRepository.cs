using Microsoft.EntityFrameworkCore;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.Persistence.Repositories;

public class TagRepository : Repository<Tag>
{
    private readonly FeatureFlagDbContext _context;

    public TagRepository(FeatureFlagDbContext context) : base(context)
    {
        _context = context;
    }

    public new async Task<IReadOnlyList<Tag>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        return await _context.Tags
            .OrderBy(t => t.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }
}
