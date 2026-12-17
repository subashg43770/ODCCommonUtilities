using OutSystems.ExternalLibraries.SDK;

namespace ODCCommonUtilities.External;

[OSInterface(
    Name = "ODCCommonUtilities",
    Description = "Reusable JSON and common utility actions for OutSystems Developer Cloud.",
    IconResourceName = "ODCCommonUtilities.External.Resources.ODCCommonUtilities.png")]
public interface IOdcCommonUtilities
{
    [OSAction(Description = "Validates JSON syntax and returns a JSON result envelope.")]
    string ValidateJSON(string jsonText);

    [OSAction(Description = "Formats valid JSON with indentation.")]
    string FormatJSON(string jsonText);

    [OSAction(Description = "Minifies valid JSON.")]
    string MinifyJSON(string jsonText);

    [OSAction(Description = "Returns the JSON value at an RFC 6901 JSON Pointer. The result is JSON text.")]
    string GetJSONProperty(string jsonText, string jsonPointer);

    [OSAction(Description = "Checks whether a JSON Pointer resolves to a property or array item.")]
    bool JSONPropertyExists(string jsonText, string jsonPointer);

    [OSAction(Description = "Returns the JSON value type at a JSON Pointer.")]
    string GetJSONType(string jsonText, string jsonPointer);

    [OSAction(Description = "Compares two JSON documents structurally.")]
    bool CompareJSON(string json1, string json2);

    [OSAction(Description = "Returns structural differences between two JSON documents as JSON text.")]
    string GetJSONDifferences(string json1, string json2);

    [OSAction(Description = "Recursively merges two JSON objects. Values in the second object take precedence.")]
    string MergeJSON(string json1, string json2);

    [OSAction(Description = "Sets or adds a property or replaces an array item using JSON Pointer.")]
    string SetJSONProperty(string jsonText, string jsonPointer, string valueJSON);

    [OSAction(Description = "Removes a property or array item using JSON Pointer.")]
    string RemoveJSONProperty(string jsonText, string jsonPointer);

    [OSAction(Description = "Escapes a text value as a JSON string literal.")]
    string EscapeJSONString(string inputText);

    [OSAction(Description = "Unescapes a JSON string literal.")]
    string UnescapeJSONString(string inputText);

    [OSAction(Description = "Trims leading and trailing whitespace.")]
    string TrimSafe(string inputText);

    [OSAction(Description = "Checks whether text is null, empty, or whitespace.")]
    bool IsNullOrEmpty(string inputText);

    [OSAction(Description = "Normalizes whitespace runs to one space.")]
    string NormalizeWhitespace(string inputText);

    [OSAction(Description = "Rounds a number to the requested decimal precision.")]
    decimal RoundToPrecision(decimal value, int precision);

    [OSAction(Description = "Calculates a percentage. Returns zero when total is zero.")]
    decimal CalculatePercentage(decimal value, decimal total);

    [OSAction(Description = "Checks whether a value is within an inclusive range.")]
    bool IsWithinRange(decimal value, decimal minimum, decimal maximum);

    [OSAction(Description = "Returns the number clamped to an inclusive range.")]
    decimal ClampNumber(decimal value, decimal minimum, decimal maximum);

    [OSAction(Description = "Returns the number of calendar days between two dates.")]
    int GetDaysBetween(DateTime startDate, DateTime endDate);

    [OSAction(Description = "Checks whether a date falls on Saturday or Sunday.")]
    bool IsWeekend(DateTime date);

    [OSAction(Description = "Returns true when a text list contains no items.")]
    bool IsStringListEmpty(List<string> values);

    [OSAction(Description = "Returns the first non-empty value, or an empty string.")]
    string GetFirstNonEmptyValue(List<string> values);

    [OSAction(Description = "Compares two strings using ordinal case-insensitive comparison.")]
    bool IsEqualIgnoreCase(string first, string second);
}
