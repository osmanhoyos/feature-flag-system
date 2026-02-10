namespace UnoSquare.FeatureFlagSystem.SharedKernel.Returns;

public record Error(string Code, string Message, IEnumerable<string>? Validations = null)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public static readonly Error NullValue = new("Error.NullValue", "Null value was provided");
}
