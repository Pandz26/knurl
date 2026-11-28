using Knurl.SpokeTension.Core.Analysis;
using Knurl.SpokeTension.Core.Domain;
using Knurl.SpokeTension.Core.Profiles;

namespace Knurl.SpokeTension.Core.Tests.Analysis;

public class WheelAnalyzerTests
{
    private static SpokeBuild DirectKgfBuild(int spokeCount, double?[] right, double?[]? left = null, VarianceTolerance variance = VarianceTolerance.Twenty)
    {
        var build = new SpokeBuild
        {
            Name = "Test build",
            SpokeCount = spokeCount,
            EntryMode = EntryMode.DirectKgf,
            Variance = variance,
        };
        build.Right.Readings.AddRange(right);
        if (left is not null) build.Left.Readings.AddRange(left);
        return build;
    }

    [Fact]
    public void Mean_MatchesHandWorkedFixture()
    {
        // 100, 110, 90, 105, 95 -> mean 100
        var build = DirectKgfBuild(5, [100, 110, 90, 105, 95]);

        var analysis = WheelAnalyzer.Analyze(build, profile: null);

        Assert.Equal(100.0, analysis.Right.MeanKgf, precision: 9);
    }

    [Fact]
    public void SampleStdDev_MatchesHandWorkedFixture()
    {
        // deviations from mean 100: 0, 10, -10, 5, -5 -> sum of squares 250 / (5-1) = 62.5 -> sqrt = 7.905694150420949...
        var build = DirectKgfBuild(5, [100, 110, 90, 105, 95]);

        var analysis = WheelAnalyzer.Analyze(build, profile: null);

        Assert.Equal(7.905694150420949, analysis.Right.StdDevKgf, precision: 9);
    }

    [Theory]
    [InlineData(VarianceTolerance.Ten, 110, 90)]
    [InlineData(VarianceTolerance.Fifteen, 115, 85)]
    [InlineData(VarianceTolerance.Twenty, 120, 80)]
    [InlineData(VarianceTolerance.TwentyFive, 125, 75)]
    public void Limits_AreMeanTimesOnePlusOrMinusVariance(VarianceTolerance variance, double expectedUpper, double expectedLower)
    {
        var build = DirectKgfBuild(1, [100], variance: variance);

        var analysis = WheelAnalyzer.Analyze(build, profile: null);

        Assert.Equal(expectedUpper, analysis.Right.UpperLimitKgf, precision: 9);
        Assert.Equal(expectedLower, analysis.Right.LowerLimitKgf, precision: 9);
    }

    [Fact]
    public void PerSpokePassFail_FlagsValuesOutsideLimits()
    {
        // mean = 103, upper (10%) = 113.3, lower = 92.7
        var build = DirectKgfBuild(5, [100, 125, 90, 105, 95], variance: VarianceTolerance.Ten);

        var analysis = WheelAnalyzer.Analyze(build, profile: null);
        var statuses = analysis.Right.Spokes.Take(5).Select(s => s.Status).ToArray();

        Assert.Equal(
            [SpokeStatus.Pass, SpokeStatus.Fail, SpokeStatus.Fail, SpokeStatus.Pass, SpokeStatus.Pass],
            statuses);
    }

    [Fact]
    public void EmptySide_DoesNotThrow_AndReportsZeroSampleCount()
    {
        var build = DirectKgfBuild(8, [null, null, null, null, null, null, null, null]);

        var analysis = WheelAnalyzer.Analyze(build, profile: null);

        Assert.Equal(0, analysis.Right.SampleCount);
        Assert.Equal(0.0, analysis.Right.MeanKgf);
        Assert.Equal(0.0, analysis.Right.StdDevKgf);
        Assert.All(analysis.Right.Spokes, s => Assert.Equal(SpokeStatus.Empty, s.Status));
    }

    [Fact]
    public void PartiallyFilledSide_DoesNotThrow_AndOnlyAveragesEnteredSpokes()
    {
        var build = DirectKgfBuild(5, [100, null, 90, null, null]);

        var analysis = WheelAnalyzer.Analyze(build, profile: null);

        Assert.Equal(2, analysis.Right.SampleCount);
        Assert.Equal(95.0, analysis.Right.MeanKgf, precision: 9);
        Assert.Equal(SpokeStatus.Empty, analysis.Right.Spokes[1].Status);
        Assert.Equal(SpokeStatus.Empty, analysis.Right.Spokes[3].Status);
    }

    [Fact]
    public void ReadingsListShorterThanSpokeCount_DoesNotThrow()
    {
        var build = DirectKgfBuild(16, [100, 100]); // only 2 of 16 total (8 per side) spokes have readings

        var analysis = WheelAnalyzer.Analyze(build, profile: null);

        Assert.Equal(build.SpokeCountPerSide, analysis.Right.Spokes.Count);
        Assert.Equal(2, analysis.Right.SampleCount);
    }

    [Fact]
    public void SingleSample_StdDevIsZero_AndDoesNotThrow()
    {
        var build = DirectKgfBuild(1, [100]);

        var analysis = WheelAnalyzer.Analyze(build, profile: null);

        Assert.Equal(1, analysis.Right.SampleCount);
        Assert.Equal(0.0, analysis.Right.StdDevKgf);
    }

    [Fact]
    public void LeftToRightRatio_IsComputedAsPercentage()
    {
        var build = DirectKgfBuild(2, right: [200, 200], left: [100, 100]);

        var analysis = WheelAnalyzer.Analyze(build, profile: null);

        Assert.NotNull(analysis.LeftToRightRatioPercent);
        Assert.Equal(50.0, analysis.LeftToRightRatioPercent.Value, precision: 9);
    }

    [Fact]
    public void LeftToRightRatio_IsNullWhenEitherSideIsEmpty()
    {
        var build = DirectKgfBuild(2, right: [200, 200], left: [null, null]);

        var analysis = WheelAnalyzer.Analyze(build, profile: null);

        Assert.Null(analysis.LeftToRightRatioPercent);
    }

    [Theory]
    [InlineData(130, true)]
    [InlineData(100, false)]
    public void AdvisoryFlag_ReflectsTargetWindow(double meanValue, bool expectedOutside)
    {
        var build = DirectKgfBuild(1, [meanValue]);
        build.RightTargetWindow = new TargetWindow(90, 120);

        var analysis = WheelAnalyzer.Analyze(build, profile: null);

        Assert.Equal(expectedOutside, analysis.Right.IsMeanOutsideTargetWindow);
    }

    [Fact]
    public void AdvisoryFlag_IsFalseWhenSideIsEmpty()
    {
        var build = DirectKgfBuild(3, [null, null, null]);

        var analysis = WheelAnalyzer.Analyze(build, profile: null);

        Assert.False(analysis.Right.IsMeanOutsideTargetWindow);
    }

    [Fact]
    public void MeterReadingMode_ConvertsThroughProfile_AndFlagsOutOfRangeReadingsByDirection()
    {
        var profile = new SpokeProfile
        {
            Id = "test",
            DisplayName = "Test",
            Description = "Test profile",
            CalibrationPoints = [new CalibrationPoint(10, 50), new CalibrationPoint(20, 100)],
        };

        var build = new SpokeBuild { SpokeCount = 4, EntryMode = EntryMode.MeterReading, Variance = VarianceTolerance.Twenty };
        build.Right.Readings.AddRange([10, 15, 25, 5]); // 25 is above the table, 5 is below it

        var analysis = WheelAnalyzer.Analyze(build, profile);

        // mean of {50,75} = 62.5; 20% limits => [50, 75], both edge-inclusive.
        Assert.Equal(SpokeStatus.Pass, analysis.Right.Spokes[0].Status);
        Assert.Equal(50.0, analysis.Right.Spokes[0].Kgf);
        Assert.Equal(SpokeStatus.Pass, analysis.Right.Spokes[1].Status);
        Assert.Equal(75.0, analysis.Right.Spokes[1].Kgf);
        Assert.Equal(SpokeStatus.AboveMeterRange, analysis.Right.Spokes[2].Status);
        Assert.Null(analysis.Right.Spokes[2].Kgf);
        Assert.Equal(SpokeStatus.BelowMeterRange, analysis.Right.Spokes[3].Status);
        Assert.Null(analysis.Right.Spokes[3].Kgf);
        Assert.Equal(2, analysis.Right.SampleCount); // both out-of-range readings excluded from the sample
    }

    [Theory]
    [InlineData(10)]
    [InlineData(60)]
    public void SpokeCount_ClampsToValidRange(int requested)
    {
        var build = new SpokeBuild { SpokeCount = requested };

        Assert.InRange(build.SpokeCount, SpokeBuild.MinSpokeCount, SpokeBuild.MaxSpokeCount);
    }

    [Theory]
    [InlineData(32, 32)]  // already even - unchanged
    [InlineData(33, 34)]  // odd, mid-range - rounds up
    [InlineData(47, 48)]  // odd, one below the (even) max - still rounds up, stays in range
    [InlineData(17, 18)]  // odd, one above the (even) min - rounds up
    public void SpokeCount_RoundsOddInputUpToEven(int requested, int expected)
    {
        var build = new SpokeBuild { SpokeCount = requested };

        Assert.Equal(expected, build.SpokeCount);
        Assert.Equal(expected / 2, build.SpokeCountPerSide);
    }
}
