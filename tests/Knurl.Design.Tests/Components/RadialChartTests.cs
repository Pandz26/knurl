using Bunit;
using Knurl.Design.Components;

namespace Knurl.Design.Tests.Components;

public class RadialChartTests : BunitContext
{
    private static IReadOnlyList<RadialChartSeries> TwoSeries(int count) =>
    [
        new(
            "Left",
            "--knurl-color-primary",
            Enumerable.Range(0, count).Select(i => new RadialChartPoint(100 + i, i == 2)).ToList(),
            Mean: 105,
            LowerLimit: 90,
            UpperLimit: 120),
        new(
            "Right",
            "--knurl-color-accent",
            Enumerable.Range(0, count).Select(i => new RadialChartPoint(95 + i, false)).ToList(),
            Mean: 100,
            LowerLimit: 85,
            UpperLimit: 115),
    ];

    [Theory]
    [InlineData(16)]
    [InlineData(32)]
    [InlineData(48)]
    public void RendersWithoutThrowing_AtVariousPointCounts(int count)
    {
        var cut = Render<RadialChart>(p => p
            .Add(c => c.PointCount, count)
            .Add(c => c.Series, TwoSeries(count))
            .Add(c => c.MaxValue, RadialChart.RoundUpAxisMax(100 + count))
            .Add(c => c.Unit, "kgf")
            .Add(c => c.Title, "Test chart"));

        Assert.Contains("<svg", cut.Markup);
        Assert.Contains("Left", cut.Markup);
        Assert.Contains("Right", cut.Markup);
    }

    [Fact]
    public void RendersWithNoData_WithoutThrowing()
    {
        IReadOnlyList<RadialChartSeries> emptySeries =
        [
            new("Left", "--knurl-color-primary", Enumerable.Repeat(new RadialChartPoint(null, false), 32).ToList(), null, null, null),
        ];

        var cut = Render<RadialChart>(p => p
            .Add(c => c.PointCount, 32)
            .Add(c => c.Series, emptySeries)
            .Add(c => c.MaxValue, 120));

        Assert.Contains("no data entered", cut.Markup);
    }

    [Theory]
    [InlineData(9.0, 10.0)]
    [InlineData(45.0, 50.0)]
    [InlineData(101.0, 125.0)]
    [InlineData(118.0, 125.0)]
    public void RoundUpAxisMax_RoundsToACleanCeiling(double raw, double expected)
    {
        Assert.Equal(expected, RadialChart.RoundUpAxisMax(raw));
    }
}
