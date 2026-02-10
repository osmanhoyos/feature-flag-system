using System.Text.Json;

namespace UnoSquare.FeatureFlagSystem.SharedKernel.Utilities;

/// <summary>
/// Utility methods for JSON operations
/// </summary>
public static class JsonHelper
{
    /// <summary>
    /// Parses a JSON string to a list of strings
    /// Returns null if the JSON is invalid or empty
    /// </summary>
    /// <param name="json">JSON string to parse</param>
    /// <returns>List of strings or null</returns>
    public static List<string>? ParseJsonArrayOrNull(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Parses a JSON string to a list of strings
    /// Returns empty list if the JSON is invalid or empty
    /// </summary>
    /// <param name="json">JSON string to parse</param>
    /// <returns>List of strings (never null)</returns>
    public static List<string> ParseJsonArrayOrEmpty(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return new List<string>();

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }

    /// <summary>
    /// Serializes a list of strings to JSON
    /// </summary>
    /// <param name="items">List of strings to serialize</param>
    /// <returns>JSON string or null if list is null/empty</returns>
    public static string? SerializeToJson(List<string>? items)
    {
        if (items == null || items.Count == 0)
            return null;

        return JsonSerializer.Serialize(items);
    }
}
