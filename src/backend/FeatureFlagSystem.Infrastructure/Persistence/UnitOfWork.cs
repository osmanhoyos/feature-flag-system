using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance.Repositories;
using UnoSquare.FeatureFlagSystem.Domain.Entities;
using UnoSquare.FeatureFlagSystem.Infrastructure.Persistence.Repositories;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly FeatureFlagDbContext _context;
    private IRepository<FeatureFlag>? _featureFlags;
    private IRepository<Domain.Entities.Environment>? _environments;
    private IFlagEnvironmentSettingRepository? _flagEnvironmentSettings;
    private IRepository<Tag>? _tags;
    private IAuditLogRepository? _auditLogs;
    private IFeatureFlagHistoryRepository? _flagHistories;

    public UnitOfWork(FeatureFlagDbContext context)
    {
        _context = context;
    }

    public IRepository<FeatureFlag> FeatureFlags =>
        _featureFlags ??= new FeatureFlagRepository(_context);

    public IRepository<Domain.Entities.Environment> Environments =>
        _environments ??= new EnvironmentRepository(_context);

    public IFlagEnvironmentSettingRepository FlagEnvironmentSettings =>
        _flagEnvironmentSettings ??= new FlagEnvironmentSettingRepository(_context);

    public IRepository<Tag> Tags =>
        _tags ??= new TagRepository(_context);

    public IAuditLogRepository AuditLogs =>
        _auditLogs ??= new AuditLogRepository(_context);

    public IFeatureFlagHistoryRepository FlagHistories =>
        _flagHistories ??= new FeatureFlagHistoryRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
