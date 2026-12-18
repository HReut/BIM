using ArcStr.Core;

namespace ArcStr.Core.Tests;

public class ToleranceTests
{
    [Fact]
    public void ZeroTolerance_AcceptsFloatingPointNoise()
    {
        // 200 mm round-tripped through Revit's feet representation.
        var measured = Units.FeetToMm(Units.MmToFeet(200));
        Assert.True(Tolerance.Within(measured, 200, toleranceMm: 0));
    }

    [Fact]
    public void ZeroTolerance_RejectsTheSpecExample_Column200Vs250()
    {
        Assert.False(Tolerance.Within(250, 200, toleranceMm: 0));
    }

    [Theory]
    [InlineData(200.1, true)]   // exactly at the epsilon
    [InlineData(200.11, false)] // just beyond it
    [InlineData(199.9, true)]
    public void ZeroTolerance_BoundaryIsTheInternalEpsilon(double measured, bool expected)
    {
        Assert.Equal(expected, Tolerance.Within(measured, 200, toleranceMm: 0));
    }

    [Theory]
    [InlineData(205, 5, true)]
    [InlineData(205.1, 5, true)]
    [InlineData(205.2, 5, false)]
    public void UserTolerance_AddsToEpsilon(double measured, double tolerance, bool expected)
    {
        Assert.Equal(expected, Tolerance.Within(measured, 200, tolerance));
    }

    [Fact]
    public void NegativeTolerance_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Tolerance.Within(200, 200, -1));
    }
}
