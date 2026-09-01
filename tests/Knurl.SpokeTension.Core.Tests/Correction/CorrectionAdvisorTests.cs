using Knurl.SpokeTension.Core.Analysis;
using Knurl.SpokeTension.Core.Correction;
using Knurl.SpokeTension.Core.Domain;

namespace Knurl.SpokeTension.Core.Tests.Correction;

public class CorrectionAdvisorTests
{
    // Reference turns below are computed independently (PowerShell, double precision) from the
    // same ΔT ≈ (A·E/L)·Δx model implemented by CorrectionAdvisor, at a typical 260mm spoke
    // length, 56 TPI thread, and the default 0.65 efficiency factor.

    [Fact]
    public void Estimate_Round2mmSpoke_ProducesSaneTurnCount()
    {
        // current 100kgf, target (side mean) 120kgf => deltaT +20kgf
        var result = CorrectionAdvisor.Estimate(
            spokeIndex: 1, WheelSide.Right, currentKgf: 100, targetKgf: 120,
            spokeLengthMm: 260, thinSectionDiameterMm: 2.0, threadPitchTpi: 56, efficiency: 0.65);

        Assert.True(result.IsAvailable);
        Assert.Equal(CorrectionDirection.Tighten, result.Direction);
        Assert.Equal(0.25, result.Turns!.Value, precision: 9);
        Assert.Equal("tighten ¼ turn (estimate)", result.Display);
        Assert.InRange(result.Turns!.Value, 0.05, 2.0); // sane hand-adjustable range
    }

    [Fact]
    public void Estimate_ButtedSpoke_NeedsMoreTurnsThanRoundSpoke_ForSameDeltaT()
    {
        var round = CorrectionAdvisor.Estimate(
            1, WheelSide.Right, currentKgf: 100, targetKgf: 120,
            spokeLengthMm: 260, thinSectionDiameterMm: 2.0, threadPitchTpi: 56, efficiency: 0.65);

        var butted = CorrectionAdvisor.Estimate(
            1, WheelSide.Right, currentKgf: 100, targetKgf: 120,
            spokeLengthMm: 260, thinSectionDiameterMm: 1.8, threadPitchTpi: 56, efficiency: 0.65);

        Assert.Equal(0.25, round.Turns!.Value, precision: 9);
        Assert.Equal(0.375, butted.Turns!.Value, precision: 9);
        // Thinner cross-section => more compliant => more turns needed for the same tension change.
        Assert.True(Math.Abs(butted.Turns!.Value) > Math.Abs(round.Turns!.Value));
    }

    [Fact]
    public void Estimate_OvertensionedSpoke_RecommendsLoosening()
    {
        // current 132kgf, target (side mean) 120kgf => deltaT -12kgf
        var result = CorrectionAdvisor.Estimate(
            1, WheelSide.Right, currentKgf: 132, targetKgf: 120,
            spokeLengthMm: 260, thinSectionDiameterMm: 2.0, threadPitchTpi: 56, efficiency: 0.65);

        Assert.Equal(CorrectionDirection.Loosen, result.Direction);
        Assert.Equal(-0.125, result.Turns!.Value, precision: 9);
        Assert.Equal("loosen ⅛ turn (estimate)", result.Display);
    }

    [Fact]
    public void Estimate_MissingSpokeLength_IsUnavailable()
    {
        var result = CorrectionAdvisor.Estimate(
            1, WheelSide.Right, 100, 120, spokeLengthMm: null, thinSectionDiameterMm: 2.0, threadPitchTpi: 56, efficiency: 0.65);

        Assert.False(result.IsAvailable);
        Assert.Null(result.Turns);
        Assert.NotNull(result.UnavailableReason);
    }

    [Fact]
    public void Estimate_MissingThinSectionDiameter_IsUnavailable()
    {
        var result = CorrectionAdvisor.Estimate(
            1, WheelSide.Right, 100, 120, spokeLengthMm: 260, thinSectionDiameterMm: null, threadPitchTpi: 56, efficiency: 0.65);

        Assert.False(result.IsAvailable);
        Assert.Null(result.Turns);
        Assert.NotNull(result.UnavailableReason);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Estimate_NonPositiveThreadPitch_Throws(double pitch)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CorrectionAdvisor.Estimate(1, WheelSide.Right, 100, 120, 260, 2.0, pitch, 0.65));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-0.5)]
    public void Estimate_NonPositiveEfficiency_Throws(double efficiency)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CorrectionAdvisor.Estimate(1, WheelSide.Right, 100, 120, 260, 2.0, 56, efficiency));
    }

    [Fact]
    public void EstimateForSide_MatchesSpokeCountAndFlagsEmptySpokesAsUnavailable()
    {
        var build = new SpokeBuild { SpokeCount = 16, EntryMode = EntryMode.DirectKgf };
        build.Right.Readings.AddRange([100.0, null, 110.0]);
        var analysis = WheelAnalyzer.Analyze(build, profile: null);

        var corrections = CorrectionAdvisor.EstimateForSide(build, WheelSide.Right, analysis.Right, spokeLengthMm: 260, thinSectionDiameterMm: 2.0);

        Assert.Equal(build.SpokeCount, corrections.Count);
        Assert.False(corrections[1].IsAvailable); // no reading entered for spoke 2
        Assert.True(corrections[0].IsAvailable);
    }
}
