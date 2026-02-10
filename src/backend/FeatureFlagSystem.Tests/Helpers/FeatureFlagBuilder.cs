using Bogus;
using UnoSquare.FeatureFlagSystem.Domain.Entities;
using UnoSquare.FeatureFlagSystem.Domain.Enums;

namespace UnoSquare.FeatureFlagSystem.Tests.Helpers;

public static class FeatureFlagBuilder
{
    private static readonly Faker _faker = new();

    public static FeatureFlag Build()
    {
        var createParams = new FeatureFlag.Operations.Create(
            Name: _faker.Commerce.ProductName(),
            Key: _faker.Lorem.Slug(),
            Description: _faker.Lorem.Sentence(),
            Type: FlagType.Boolean,
            CreatedBy: _faker.Internet.UserName()
        );

        var result = FeatureFlag.Create(createParams);

        return result.IsSuccess ? result.Value : throw new InvalidOperationException("Failed to create test FeatureFlag");
    }

    public static List<FeatureFlag> BuildList(int count)
    {
        var flags = new List<FeatureFlag>();
        for (var index = 0; index < count; index++)
        {
            flags.Add(Build());
        }
        return flags;
    }
}
