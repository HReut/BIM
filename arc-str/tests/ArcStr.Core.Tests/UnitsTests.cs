using ArcStr.Core;

namespace ArcStr.Core.Tests;

public class UnitsTests
{
    [Fact]
    public void OneFootIs304Point8Mm() => Assert.Equal(304.8, Units.FeetToMm(1), precision: 10);

    [Fact]
    public void RoundTrip() => Assert.Equal(250, Units.FeetToMm(Units.MmToFeet(250)), precision: 9);
}
