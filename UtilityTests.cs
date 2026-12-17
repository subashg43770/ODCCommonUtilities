using ODCCommonUtilities.External;
using Xunit;

namespace ODCCommonUtilities.Tests;

public sealed class UtilityTests
{
    private readonly OdcCommonUtilities _sut = new();

    [Fact]
    public void NormalizeWhitespace_CollapsesWhitespace()
    {
        Assert.Equal("Subash Kumar", _sut.NormalizeWhitespace("  Subash   Kumar \t "));
    }

    [Fact]
    public void RoundToPrecision_UsesAwayFromZero()
    {
        Assert.Equal(1.3m, _sut.RoundToPrecision(1.25m, 1));
    }

    [Fact]
    public void Percentage_ReturnsZeroForZeroTotal()
    {
        Assert.Equal(0m, _sut.CalculatePercentage(10m, 0m));
    }

    [Fact]
    public void ClampNumber_ClampsToRange()
    {
        Assert.Equal(100m, _sut.ClampNumber(150m, 0m, 100m));
    }

    [Fact]
    public void GetDaysBetween_UsesCalendarDates()
    {
        Assert.Equal(2, _sut.GetDaysBetween(
            new DateTime(2026, 12, 1, 23, 0, 0),
            new DateTime(2026, 12, 3, 1, 0, 0)));
    }

    [Fact]
    public void IsWeekend_RecognizesSaturday()
    {
        Assert.True(_sut.IsWeekend(new DateTime(2026, 12, 19)));
    }
}
