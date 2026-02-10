namespace UnoSquare.FeatureFlagSystem.Api.Endpoints;

/// <summary>
/// Marker interface for self-contained endpoints that can be auto-discovered
/// </summary>
public interface IEndpoint
{
    /// <summary>
    /// Maps this endpoint to the route builder
    /// </summary>
    static abstract void Map(IEndpointRouteBuilder app);
}
