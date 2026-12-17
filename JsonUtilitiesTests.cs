using System.Text.Json;
using ODCCommonUtilities.External;
using Xunit;

namespace ODCCommonUtilities.Tests;

public sealed class JsonUtilitiesTests
{
    private readonly OdcCommonUtilities _sut = new();

    [Theory]
    [InlineData("{\"name\":\"Subash\"}", true)]
    [InlineData("{invalid}", false)]
    [InlineData("[]", true)]
    [InlineData("null", true)]
    [InlineData("", false)]
    public void ValidateJSON_ReturnsExpectedValidity(string input, bool expected)
    {
        using var result = JsonDocument.Parse(_sut.ValidateJSON(input));
        Assert.Equal(expected, result.RootElement.GetProperty("IsValid").GetBoolean());
    }

    [Fact]
    public void Pointer_ResolvesNestedProperty()
    {
        var result = _sut.GetJSONProperty(
            """{"customer":{"name":"Subash"}}""",
            "/customer/name");

        Assert.Equal("\"Subash\"", result);
    }

    [Fact]
    public void Pointer_DistinguishesNullFromMissing()
    {
        var json = """{"present":null}""";
        Assert.True(_sut.JSONPropertyExists(json, "/present"));
        Assert.False(_sut.JSONPropertyExists(json, "/missing"));
        Assert.Equal("Null", _sut.GetJSONType(json, "/present"));
    }

    [Fact]
    public void CompareJSON_IgnoresObjectPropertyOrder()
    {
        Assert.True(_sut.CompareJSON(
            """{"a":1,"b":2}""",
            """{"b":2,"a":1}"""));
    }

    [Fact]
    public void CompareJSON_PreservesArrayOrder()
    {
        Assert.False(_sut.CompareJSON(
            """{"a":[1,2]}""",
            """{"a":[2,1]}"""));
    }

    [Fact]
    public void MergeJSON_RecursivelyMergesObjectsAndReplacesArrays()
    {
        var result = _sut.MergeJSON(
            """{"customer":{"name":"A","age":20},"items":[1,2]}""",
            """{"customer":{"city":"Coimbatore"},"items":[3]}""");

        using var doc = JsonDocument.Parse(result);
        Assert.Equal("A", doc.RootElement.GetProperty("customer").GetProperty("name").GetString());
        Assert.Equal("Coimbatore", doc.RootElement.GetProperty("customer").GetProperty("city").GetString());
        Assert.Equal(1, doc.RootElement.GetProperty("items").GetArrayLength());
    }

    [Fact]
    public void SetJSONProperty_AddsRootProperty()
    {
        var result = _sut.SetJSONProperty("""{"a":1}""", "/b", "2");
        using var doc = JsonDocument.Parse(result);
        Assert.Equal(2, doc.RootElement.GetProperty("b").GetInt32());
    }

    [Fact]
    public void SetJSONProperty_AppendsArrayItemWithDash()
    {
        var result = _sut.SetJSONProperty("""{"items":[1]}""", "/items/-", "2");
        using var doc = JsonDocument.Parse(result);
        Assert.Equal(2, doc.RootElement.GetProperty("items").GetArrayLength());
    }

    [Fact]
    public void RemoveJSONProperty_RemovesNestedProperty()
    {
        var result = _sut.RemoveJSONProperty(
            """{"customer":{"name":"A","age":20}}""",
            "/customer/age");

        using var doc = JsonDocument.Parse(result);
        Assert.False(doc.RootElement.GetProperty("customer").TryGetProperty("age", out _));
    }

    [Fact]
    public void Pointer_EscapesSlashInPropertyName()
    {
        Assert.Equal("\"value\"", _sut.GetJSONProperty(
            """{"a/b":"value"}""", "/a~1b"));
    }
}
