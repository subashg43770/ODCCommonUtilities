using System.Text.Json;
using ODCCommonUtilities.External.Json;
using ODCCommonUtilities.External.Utilities;

namespace ODCCommonUtilities.External;

public sealed class OdcCommonUtilities : IOdcCommonUtilities
{
    public string ValidateJSON(string jsonText) =>
        JsonValidator.ToJson(JsonValidator.Validate(jsonText));

    public string FormatJSON(string jsonText) => JsonFormatter.Format(jsonText);

    public string MinifyJSON(string jsonText) => JsonFormatter.Minify(jsonText);

    public string GetJSONProperty(string jsonText, string jsonPointer) =>
        JsonNavigator.GetValue(jsonText, jsonPointer);

    public bool JSONPropertyExists(string jsonText, string jsonPointer) =>
        JsonNavigator.Exists(jsonText, jsonPointer);

    public string GetJSONType(string jsonText, string jsonPointer) =>
        JsonNavigator.GetType(jsonText, jsonPointer);

    public bool CompareJSON(string json1, string json2) =>
        JsonComparer.AreEqual(json1, json2);

    public string GetJSONDifferences(string json1, string json2) =>
        JsonComparer.GetDifferences(json1, json2);

    public string MergeJSON(string json1, string json2) =>
        JsonTransformer.Merge(json1, json2);

    public string SetJSONProperty(string jsonText, string jsonPointer, string valueJSON) =>
        JsonTransformer.Set(jsonText, jsonPointer, valueJSON);

    public string RemoveJSONProperty(string jsonText, string jsonPointer) =>
        JsonTransformer.Remove(jsonText, jsonPointer);

    public string EscapeJSONString(string inputText) =>
        JsonSerializer.Serialize(inputText ?? "");

    public string UnescapeJSONString(string inputText) =>
        JsonSerializer.Deserialize<string>(inputText)
        ?? "";

    public string TrimSafe(string inputText) => StringUtilities.TrimSafe(inputText);

    public bool IsNullOrEmpty(string inputText) => StringUtilities.IsNullOrEmpty(inputText);

    public string NormalizeWhitespace(string inputText) =>
        StringUtilities.NormalizeWhitespace(inputText);

    public decimal RoundToPrecision(decimal value, int precision) =>
        NumberUtilities.Round(value, precision);

    public decimal CalculatePercentage(decimal value, decimal total) =>
        NumberUtilities.Percentage(value, total);

    public bool IsWithinRange(decimal value, decimal minimum, decimal maximum) =>
        NumberUtilities.IsWithinRange(value, minimum, maximum);

    public decimal ClampNumber(decimal value, decimal minimum, decimal maximum) =>
        NumberUtilities.Clamp(value, minimum, maximum);

    public int GetDaysBetween(DateTime startDate, DateTime endDate) =>
        DateUtilities.DaysBetween(startDate, endDate);

    public bool IsWeekend(DateTime date) => DateUtilities.IsWeekend(date);

    public bool IsStringListEmpty(List<string> values) =>
        CollectionUtilities.IsEmpty(values);

    public string GetFirstNonEmptyValue(List<string> values) =>
        StringUtilities.GetFirstNonEmpty(values);

    public bool IsEqualIgnoreCase(string first, string second) =>
        StringUtilities.EqualsIgnoreCase(first, second);
}
