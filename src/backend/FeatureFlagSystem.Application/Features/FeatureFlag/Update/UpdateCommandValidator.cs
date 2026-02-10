using FluentValidation;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;

namespace UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Update;

internal class UpdateCommandValidator : AbstractValidator<UpdateCommand>
{
    private readonly IUnitOfWork _db;

    public UpdateCommandValidator(IUnitOfWork db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));

        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Id is required");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required")
            .MaximumLength(200)
            .WithMessage("Name must not exceed 200 characters");

        RuleFor(x => x.Key)
            .NotEmpty()
            .WithMessage("Key is required")
            .MaximumLength(200)
            .WithMessage("Key must not exceed 200 characters")
            .Matches("^[a-zA-Z0-9_-]+$")
            .WithMessage("Key must only contain letters, numbers, underscores, and hyphens");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required");

        RuleFor(x => x)
            .MustAsync(ValidateUniqueKeyAsync)
            .WithMessage("A feature flag with the same key already exists");
    }

    private async Task<bool> ValidateUniqueKeyAsync(UpdateCommand command, CancellationToken token)
    {
        var exists = await _db.FeatureFlags.AnyAsync(x => x.Key == command.Key && x.Id != command.Id, token);
        return !exists;
    }
}
