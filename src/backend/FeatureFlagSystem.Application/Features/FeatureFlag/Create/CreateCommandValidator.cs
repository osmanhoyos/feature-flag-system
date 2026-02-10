using FluentValidation;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;

namespace UnoSquare.FeatureFlagSystem.Application.Features.FeatureFlag.Create;

internal class CreateCommandValidator : AbstractValidator<CreateCommand>
{
    private readonly IUnitOfWork _db;

    public CreateCommandValidator(IUnitOfWork db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));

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

        RuleFor(x => x.CreatedBy)
            .NotEmpty()
            .WithMessage("CreatedBy is required");

        RuleFor(x => x)
            .MustAsync(ValidateUniqueKeyAsync)
            .WithMessage("A feature flag with the same key already exists");
    }

    private async Task<bool> ValidateUniqueKeyAsync(CreateCommand command, CancellationToken token)
    {
        var exists = await _db.FeatureFlags.AnyAsync(x => x.Key == command.Key, token);
        return !exists;
    }
}
