using System.Reflection;
using UnoSquare.FeatureFlagSystem.Api.Endpoints;

namespace UnoSquare.FeatureFlagSystem.Api.ExtensionMethods;

public static class EndpointExtensions
{
    public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder app, Assembly assembly)
    {
        var endpointTypes = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && typeof(IEndpoint).IsAssignableFrom(t))
            .ToList();

        Console.WriteLine($"Found {endpointTypes.Count} endpoint types - registering all");

        foreach (var type in endpointTypes)
        {
            Console.WriteLine($"Registering endpoint: {type.Name}");
            var mapMethod = type.GetMethod("Map", BindingFlags.Public | BindingFlags.Static);
            mapMethod?.Invoke(null, [app]);
        }

        return app;
    }

    public static IEndpointRouteBuilder MapEndpoints<TMarker>(this IEndpointRouteBuilder app)
    {
        return app.MapEndpoints(typeof(TMarker).Assembly);
    }
}
