using Knurl.SpokeTension.Core.Correction;

namespace Knurl.SpokeTension.Core.Tests.Correction;

public class TurnFormatterTests
{
    [Theory]
    [InlineData(0.2753, 0.25)]
    [InlineData(0.3399, 0.375)]
    [InlineData(-0.1652, -0.125)]
    [InlineData(0.0, 0.0)]
    [InlineData(1.98, 2.0)]
    public void RoundToNearestEighth_RoundsCorrectly(double raw, double expectedRounded)
    {
        Assert.Equal(expectedRounded, TurnFormatter.RoundToNearestEighth(raw), precision: 9);
    }

    [Fact]
    public void Format_ZeroTurns_ReturnsNoAdjustmentNeeded()
    {
        var (rounded, direction, display) = TurnFormatter.Format(0.03); // rounds to 0

        Assert.Equal(0, rounded);
        Assert.Equal(CorrectionDirection.None, direction);
        Assert.Contains("no adjustment", display);
    }

    [Fact]
    public void Format_PositiveTurns_TightensAndShowsFraction()
    {
        var (rounded, direction, display) = TurnFormatter.Format(0.2753); // -> 0.25 -> quarter

        Assert.Equal(0.25, rounded, precision: 9);
        Assert.Equal(CorrectionDirection.Tighten, direction);
        Assert.Equal("tighten ¼ turn (estimate)", display);
    }

    [Fact]
    public void Format_NegativeTurns_LoosensAndShowsFraction()
    {
        var (rounded, direction, display) = TurnFormatter.Format(-0.1652); // -> -0.125 -> eighth

        Assert.Equal(-0.125, rounded, precision: 9);
        Assert.Equal(CorrectionDirection.Loosen, direction);
        Assert.Equal("loosen ⅛ turn (estimate)", display);
    }

    [Fact]
    public void Format_NeverRendersARawDecimal()
    {
        var (_, _, display) = TurnFormatter.Format(0.3399);

        // No digit followed by a decimal point should appear anywhere in the rendered text.
        Assert.DoesNotContain(".", display);
    }

    [Fact]
    public void Format_WholeTurn_UsesSingularWord()
    {
        var (rounded, direction, display) = TurnFormatter.Format(1.02); // -> 1.0

        Assert.Equal(1.0, rounded, precision: 9);
        Assert.Equal(CorrectionDirection.Tighten, direction);
        Assert.Equal("tighten 1 turn (estimate)", display);
    }

    [Fact]
    public void Format_MoreThanOneTurn_UsesPluralWordAndCombinesWholeAndFraction()
    {
        var (rounded, direction, display) = TurnFormatter.Format(1.14); // -> 1.125 -> "1⅛"

        Assert.Equal(1.125, rounded, precision: 9);
        Assert.Equal(CorrectionDirection.Tighten, direction);
        Assert.Equal("tighten 1⅛ turns (estimate)", display);
    }
}
