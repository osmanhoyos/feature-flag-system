using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.SharedKernel.Messaging.Contracts;
using UnoSquare.FeatureFlagSystem.SharedKernel.Returns;

namespace UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.EnvironmentSettings.Delete;

public sealed record DeleteCommand(
    Guid FeatureFlagId,
    Guid EnvironmentId
) : ICommand<bool>;

internal sealed class DeleteHandler : ICommandHandler<DeleteCommand, bool>
{
    private readonly IUnitOfWork _db;

    public DeleteHandler(IUnitOfWork db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public async Task<Result<bool>> Handle(DeleteCommand request, CancellationToken cancellationToken)
    {
        var setting = await _db.FlagEnvironmentSettings.GetByFlagAndEnvironmentAsync(
            request.FeatureFlagId,
            request.EnvironmentId,
            cancellationToken);

        if (setting == null)
        {
            return Result.Failure<bool>(new Error(
                Code: "Setting.NotFound",
                Message: "Environment setting not found"));
        }

        await _db.FlagEnvironmentSettings.DeleteAsync(setting, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}
