using Knurl.SpokeTension.Core.Geometry;

namespace Knurl.SpokeTension.Core.Tests.Geometry;

public class DishCalculatorTests
{
    [Fact]
    public void ExpectedLeftToRightRatioPercent_MatchesHandWorkedFlangeFigures_DoubleOffset()
    {
        // offsetRight/offsetLeft * 100 = 34/17*100 = 200
        var hub = new HubGeometry(CenterToFlangeLeftMm: 17, CenterToFlangeRightMm: 34, FlangePcdMm: 45, SpokeHoleCount: 32);

        double expected = DishCalculator.ExpectedLeftToRightRatioPercent(hub);

        Assert.Equal(200.0, expected, precision: 9);
    }

    [Fact]
    public void ExpectedLeftToRightRatioPercent_MatchesHandWorkedFlangeFigures_TypicalRearHub()
    {
        // offsetRight/offsetLeft * 100 = 19/36*100 = 52.777...
        var hub = new HubGeometry(CenterToFlangeLeftMm: 36, CenterToFlangeRightMm: 19, FlangePcdMm: 45, SpokeHoleCount: 32);

        double expected = DishCalculator.ExpectedLeftToRightRatioPercent(hub);

        Assert.Equal(52.777778, expected, precision: 5);
    }

    [Fact]
    public void ExpectedLeftToRightRatioPercent_ZeroLeftOffset_Throws()
    {
        var hub = new HubGeometry(CenterToFlangeLeftMm: 0, CenterToFlangeRightMm: 20, FlangePcdMm: 45, SpokeHoleCount: 32);

        Assert.Throws<ArgumentException>(() => DishCalculator.ExpectedLeftToRightRatioPercent(hub));
    }

    [Theory]
    [InlineData(100, 100, 0.0)]
    [InlineData(110, 100, 0.10)]
    [InlineData(90, 100, 0.10)]
    [InlineData(115, 100, 0.15)]
    public void DivergenceFraction_MatchesRelativeDifference(double measured, double expected, double expectedDivergence)
    {
        double divergence = DishCalculator.DivergenceFraction(measured, expected);

        Assert.Equal(expectedDivergence, divergence, precision: 9);
    }

    [Fact]
    public void DivergenceFraction_ZeroExpected_Throws()
    {
        Assert.Throws<ArgumentException>(() => DishCalculator.DivergenceFraction(100, 0));
    }
}
