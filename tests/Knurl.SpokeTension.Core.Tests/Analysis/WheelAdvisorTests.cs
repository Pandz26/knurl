using Knurl.SpokeTension.Core.Analysis;
using Knurl.SpokeTension.Core.Domain;
using Knurl.SpokeTension.Core.Geometry;

namespace Knurl.SpokeTension.Core.Tests.Analysis;

public class WheelAdvisorTests
{
    private static SpokeBuild UniformBuild(int spokeCount, double leftKgf, double rightKgf, VarianceTolerance variance = VarianceTolerance.Twenty)
    {
        var build = new SpokeBuild { SpokeCount = spokeCount, EntryMode = EntryMode.DirectKgf, Variance = variance };
        build.Left.Readings.AddRange(Enumerable.Repeat<double?>(leftKgf, spokeCount));
        build.Right.Readings.AddRange(Enumerable.Repeat<double?>(rightKgf, spokeCount));
        return build;
    }

    [Fact]
    public void NoAdvisories_ForAUniformInRangeBuildWithNoGeometry()
    {
        var build = UniformBuild(16, 100, 100);
        build.DerivedTargetWindowSide = null;
        build.LeftTargetWindow = new TargetWindow(90, 120);
        build.RightTargetWindow = new TargetWindow(90, 120);

        var analysis = WheelAnalyzer.Analyze(build, profile: null);
        var advisories = WheelAdvisor.GetAdvisories(build, analysis);

        Assert.Empty(advisories);
    }

    [Theory]
    [InlineData(119.9, false)]
    [InlineData(120.0, true)]
    [InlineData(125.0, true)]
    public void MaxTensionDanger_FiresAtOrAboveRimMaximum_AndNotBelow(double spokeKgf, bool expectDanger)
    {
        var build = UniformBuild(16, spokeKgf, 100);
        build.Rim = new RimGeometry(ErdMm: 550, MaxSpokeTensionKgf: 120);

        var analysis = WheelAnalyzer.Analyze(build, profile: null);
        var advisories = WheelAdvisor.GetAdvisories(build, analysis);

        bool hasDanger = advisories.Any(a => a.Code == "max-tension-exceeded" && a.Severity == AdvisorySeverity.Danger);
        Assert.Equal(expectDanger, hasDanger);
    }

    [Fact]
    public void SlackDanger_FiresBelowThresholdFractionOfMean_NotAboveIt()
    {
        // SpokeCount 32 total => 16 per side. 15 spokes at 100kgf plus one outlier on that side:
        // mean = (1500+X)/16, threshold = 20% of that mean. Solving X = 0.2*mean(X) for the fixed
        // point gives 16X = 0.2*(1500+X) => 15.8X = 300 => X = 1500/79 - the outlier value at which
        // it sits exactly on its own threshold. Computed rather than transcribed by hand to avoid a
        // copy error in a 13-digit repeating decimal. Test comfortably on each side of that point
        // rather than exactly on it, since the outlier affects the very mean it's compared against.
        const double fixedPoint = 1500.0 / 79.0;

        bool DangerFiresFor(double outlierKgf)
        {
            var build = new SpokeBuild { SpokeCount = 32, EntryMode = EntryMode.DirectKgf };
            var readings = Enumerable.Repeat<double?>(100.0, 15).ToList();
            readings.Add(outlierKgf);
            build.Right.Readings.AddRange(readings);
            build.Left.Readings.AddRange(Enumerable.Repeat<double?>(100.0, 16));

            var advisories = WheelAdvisor.GetAdvisories(build, WheelAnalyzer.Analyze(build, null));
            return advisories.Any(a => a.Code == "slack-spoke" && a.Side == WheelSide.Right);
        }

        Assert.False(DangerFiresFor(fixedPoint + 0.5));
        Assert.True(DangerFiresFor(fixedPoint - 0.5));
        Assert.True(DangerFiresFor(10.0)); // clearly slack, well below any reasonable threshold
    }

    [Fact]
    public void DishDivergenceWarning_DoesNotFireBelowThreshold_FiresAboveIt()
    {
        var hub = new HubGeometry(CenterToFlangeLeftMm: 20, CenterToFlangeRightMm: 20, FlangePcdMm: 45, SpokeHoleCount: 32); // expected ratio 100%

        var belowThreshold = UniformBuild(16, 52, 50); // measured ratio 104% => 4% divergence, well under the 10% default
        belowThreshold.Hub = hub;
        var belowAdvisories = WheelAdvisor.GetAdvisories(belowThreshold, WheelAnalyzer.Analyze(belowThreshold, null));
        Assert.DoesNotContain(belowAdvisories, a => a.Code == "dish-divergence");

        var aboveThreshold = UniformBuild(16, 60, 50); // measured ratio 120% => 20% divergence, well over the 10% default
        aboveThreshold.Hub = hub;
        var aboveThresholdAdvisories = WheelAdvisor.GetAdvisories(aboveThreshold, WheelAnalyzer.Analyze(aboveThreshold, null));
        Assert.Contains(aboveThresholdAdvisories, a => a.Code == "dish-divergence" && a.Severity == AdvisorySeverity.Warning);
    }

    [Fact]
    public void DishDivergenceWarning_DoesNotFireWhileEitherSideIsOnlyPartiallyFilled()
    {
        var hub = new HubGeometry(CenterToFlangeLeftMm: 20, CenterToFlangeRightMm: 20, FlangePcdMm: 45, SpokeHoleCount: 16); // expected ratio 100%

        // Wildly diverging ratio (200%), but the right side only has 1 of 16 spokes entered -
        // its mean isn't trustworthy yet, so the warning must not fire.
        var build = new SpokeBuild { SpokeCount = 16, EntryMode = EntryMode.DirectKgf, Hub = hub };
        build.Left.Readings.AddRange(Enumerable.Repeat<double?>(100.0, 16));
        build.Right.Readings.Add(50.0); // only 1 of 16

        var advisories = WheelAdvisor.GetAdvisories(build, WheelAnalyzer.Analyze(build, null));

        Assert.DoesNotContain(advisories, a => a.Code == "dish-divergence");

        // Filling the rest of the right side at the same value should let it fire.
        build.Right.Readings.AddRange(Enumerable.Repeat<double?>(50.0, 15));
        var fullAdvisories = WheelAdvisor.GetAdvisories(build, WheelAnalyzer.Analyze(build, null));
        Assert.Contains(fullAdvisories, a => a.Code == "dish-divergence");
    }

    [Fact]
    public void DishDivergenceWarning_DoesNotFireWithoutHubGeometry()
    {
        var build = UniformBuild(16, 200, 50); // wildly diverges, but no Hub set

        var advisories = WheelAdvisor.GetAdvisories(build, WheelAnalyzer.Analyze(build, null));

        Assert.DoesNotContain(advisories, a => a.Code == "dish-divergence");
    }

    [Theory]
    [InlineData(100, false)]
    [InlineData(130, true)]
    [InlineData(80, true)]
    public void TargetWindowWarning_FiresOnlyWhenMeanOutsideWindow(double meanKgf, bool expectWarning)
    {
        var build = UniformBuild(16, meanKgf, 100);
        build.DerivedTargetWindowSide = null;
        build.LeftTargetWindow = new TargetWindow(90, 120);
        build.RightTargetWindow = new TargetWindow(90, 120);

        var advisories = WheelAdvisor.GetAdvisories(build, WheelAnalyzer.Analyze(build, null));

        bool hasWarning = advisories.Any(a => a.Code == "outside-target-window" && a.Side == WheelSide.Left);
        Assert.Equal(expectWarning, hasWarning);
    }

    [Fact]
    public void StdDevInfo_DoesNotFireWithinGoodThreshold()
    {
        var build = new SpokeBuild { SpokeCount = 16, EntryMode = EntryMode.DirectKgf };
        // mean 100, stddev small: values within ~5% spread
        build.Right.Readings.AddRange([98.0, 99.0, 100.0, 101.0, 102.0, 100.0, 100.0, 100.0, 100.0, 100.0, 100.0, 100.0, 100.0, 100.0, 100.0, 100.0]);
        build.Left.Readings.AddRange(Enumerable.Repeat<double?>(100.0, 16));

        var advisories = WheelAdvisor.GetAdvisories(build, WheelAnalyzer.Analyze(build, null));

        Assert.DoesNotContain(advisories, a => a.Code == "stddev-elevated" && a.Side == WheelSide.Right);
    }

    [Fact]
    public void StdDevInfo_FiresWithAcceptableWordingBetweenGoodAndAcceptableThresholds()
    {
        var build = new SpokeBuild { SpokeCount = 4, EntryMode = EntryMode.DirectKgf };
        // mean 100; deviations chosen to land cv between 10% and 20%
        build.Right.Readings.AddRange([85.0, 100.0, 100.0, 115.0]);
        build.Left.Readings.AddRange(Enumerable.Repeat<double?>(100.0, 4));

        var advisories = WheelAdvisor.GetAdvisories(build, WheelAnalyzer.Analyze(build, null));

        var advisory = Assert.Single(advisories, a => a.Code == "stddev-elevated" && a.Side == WheelSide.Right);
        Assert.Equal(AdvisorySeverity.Info, advisory.Severity);
        Assert.Contains("acceptable", advisory.Message);
        Assert.DoesNotContain("beyond", advisory.Message);
    }

    [Fact]
    public void StdDevInfo_FiresWithUnevenWordingBeyondAcceptableThreshold()
    {
        var build = new SpokeBuild { SpokeCount = 4, EntryMode = EntryMode.DirectKgf };
        // mean 100; wide spread => cv well above 20%
        build.Right.Readings.AddRange([50.0, 100.0, 100.0, 150.0]);
        build.Left.Readings.AddRange(Enumerable.Repeat<double?>(100.0, 4));

        var advisories = WheelAdvisor.GetAdvisories(build, WheelAnalyzer.Analyze(build, null));

        var advisory = Assert.Single(advisories, a => a.Code == "stddev-elevated" && a.Side == WheelSide.Right);
        Assert.Contains("beyond", advisory.Message);
        Assert.Contains("uneven", advisory.Message);
    }

    [Theory]
    [InlineData(0, false)]  // nothing entered
    [InlineData(5, true)]   // partially filled
    [InlineData(16, false)] // fully filled
    public void PartialSideInfo_FiresOnlyWhenSomeButNotAllSpokesEntered(int filledCount, bool expectInfo)
    {
        var build = new SpokeBuild { SpokeCount = 16, EntryMode = EntryMode.DirectKgf };
        var readings = Enumerable.Repeat<double?>(100.0, filledCount)
            .Concat(Enumerable.Repeat<double?>(null, 16 - filledCount));
        build.Right.Readings.AddRange(readings);
        build.Left.Readings.AddRange(Enumerable.Repeat<double?>(100.0, 16));

        var advisories = WheelAdvisor.GetAdvisories(build, WheelAnalyzer.Analyze(build, null));

        bool hasInfo = advisories.Any(a => a.Code == "partial-side" && a.Side == WheelSide.Right);
        Assert.Equal(expectInfo, hasInfo);
    }
}
