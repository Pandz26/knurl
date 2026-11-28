using Knurl.SpokeTension.Core.Analysis;
using Knurl.SpokeTension.Core.Balance;
using Knurl.SpokeTension.Core.Correction;
using Knurl.SpokeTension.Core.Domain;
using Knurl.SpokeTension.Core.Profiles;

namespace Knurl.SpokeTension.Core.Tests.Balance;

public class BalancePlannerTests
{
    private static SpokeBuild KgfBuild(BuildMode mode, int spokeCount, double?[] right, double?[]? left = null)
    {
        var build = new SpokeBuild
        {
            Mode = mode,
            SpokeCount = spokeCount,
            EntryMode = EntryMode.DirectKgf,
            Variance = VarianceTolerance.Fifteen,
        };
        build.Right.Readings.AddRange(right);
        if (left is not null) build.Left.Readings.AddRange(left);
        return build;
    }

    private static BalancePlan PlanFor(SpokeBuild build, SpokeProfile? profile = null)
    {
        var analysis = WheelAnalyzer.Analyze(build, profile);
        return BalancePlanner.Plan(build, analysis, profile);
    }

    [Fact]
    public void SimpleMode_IgnoresTargetWindows_AndBalancesAroundTheSidesOwnAverage()
    {
        // An entire side well under its entered window: Advanced would tell every spoke to tighten.
        // Simple mode only evens it out, so a perfectly even side needs nothing.
        var build = KgfBuild(BuildMode.Simple, 16, Enumerable.Repeat<double?>(60.0, 8).ToArray());
        build.RightTargetWindow = new TargetWindow(90, 120);
        build.DerivedTargetWindowSide = null;

        var analysis = WheelAnalyzer.Analyze(build, profile: null);
        var advisories = WheelAdvisor.GetAdvisories(build, analysis);
        var plan = BalancePlanner.Plan(build, analysis, profile: null);

        Assert.Null(analysis.Right.TargetWindow);
        Assert.False(analysis.Right.IsMeanOutsideTargetWindow);
        Assert.DoesNotContain(advisories, a => a.Code is "outside-target-window" or "no-target-window");
        Assert.Equal(60.0, plan.Right.TargetKgf!.Value, precision: 9);
        Assert.Equal(CorrectionTargetBasis.SideMean, plan.Right.TargetBasis);
        Assert.Equal(8, plan.Right.Ok);
        Assert.Empty(plan.Steps);
    }

    [Fact]
    public void AdvancedMode_SideBelowItsWindow_TellsEverySpokeToTightenTowardTheMidpoint()
    {
        var build = KgfBuild(BuildMode.Advanced, 16, Enumerable.Repeat<double?>(60.0, 8).ToArray());
        build.RightTargetWindow = new TargetWindow(90, 120);
        build.DerivedTargetWindowSide = null;

        var plan = PlanFor(build);

        Assert.Equal(105.0, plan.Right.TargetKgf!.Value, precision: 9);
        Assert.Equal(CorrectionTargetBasis.TargetWindowMidpoint, plan.Right.TargetBasis);
        Assert.Equal(8, plan.Right.Tighten);
        Assert.All(plan.Right.Spokes, s => Assert.Equal(BalanceAction.Tighten, s.Action));
    }

    [Fact]
    public void OneLooseSpoke_IsTheOnlyStep_AimingAtTheSideAverage()
    {
        // mean 97.5, ±15% => OK range 82.875-112.125; only the 80 falls outside it.
        var build = KgfBuild(BuildMode.Simple, 16, [100, 100, 100, 100, 100, 100, 100, 80]);

        var plan = PlanFor(build);

        var step = Assert.Single(plan.Steps);
        Assert.Equal(BalanceAction.Tighten, step.Action);
        Assert.Equal(WheelSide.Right, step.Side);
        Assert.Equal(8, step.SpokeIndex);
        Assert.Equal(80.0, step.CurrentKgf);
        Assert.Equal(97.5, step.TargetKgf!.Value, precision: 9);
        Assert.Equal((80 - 97.5) / 97.5, step.DeviationFraction!.Value, precision: 9);
        Assert.Equal(7, plan.Right.Ok);
        Assert.Equal(1, plan.Right.Tighten);
    }

    [Fact]
    public void Steps_AreOrderedByHowFarOffEachSpokeIs()
    {
        // mean 98.75: 70 is ~29% low, 120 is ~22% high - the looser spoke comes first.
        var build = KgfBuild(BuildMode.Simple, 16, [100, 100, 100, 100, 100, 100, 120, 70]);

        var plan = PlanFor(build);

        Assert.Equal(2, plan.Steps.Count);
        Assert.Equal((8, BalanceAction.Tighten), (plan.Steps[0].SpokeIndex, plan.Steps[0].Action));
        Assert.Equal((7, BalanceAction.Loosen), (plan.Steps[1].SpokeIndex, plan.Steps[1].Action));
    }

    [Fact]
    public void MeterMode_GivesTargetsInMeterUnits_AndPutsUnreadableSpokesFirst()
    {
        // Linear test table: reading 10 => 50 kgf, 20 => 100, 30 => 150.
        var profile = new SpokeProfile
        {
            Id = "test",
            DisplayName = "Test",
            Description = "Test profile",
            CalibrationPoints = [new CalibrationPoint(10, 50), new CalibrationPoint(20, 100), new CalibrationPoint(30, 150)],
        };
        var build = new SpokeBuild { Mode = BuildMode.Simple, SpokeCount = 10, EntryMode = EntryMode.MeterReading, Variance = VarianceTolerance.Fifteen };
        build.Right.Readings.AddRange([20, 20, 20, 14, 35]); // 100,100,100,70 kgf; 35 is off the chart

        var plan = PlanFor(build, profile);

        // mean 92.5 kgf => reading 18.5 on this table.
        Assert.Equal(2, plan.Steps.Count);
        Assert.Equal((5, BalanceAction.CheckReading), (plan.Steps[0].SpokeIndex, plan.Steps[0].Action));
        var tighten = plan.Steps[1];
        Assert.Equal((4, BalanceAction.Tighten), (tighten.SpokeIndex, tighten.Action));
        Assert.Equal(14.0, tighten.CurrentReading);
        Assert.Equal(18.5, tighten.TargetReading);
        Assert.Equal(1, plan.Right.CheckReading);
    }

    [Fact]
    public void DirectKgfMode_HasNoMeterUnits()
    {
        var build = KgfBuild(BuildMode.Simple, 16, [100, 100, 100, 100, 100, 100, 100, 80]);

        var step = Assert.Single(PlanFor(build).Steps);

        Assert.Null(step.CurrentReading);
        Assert.Null(step.TargetReading);
    }

    [Fact]
    public void TurnEstimate_IsAttached_WhenACorrectionInTheSameDirectionIsAvailable()
    {
        var build = KgfBuild(BuildMode.Simple, 16, [100, 100, 100, 100, 100, 100, 100, 80]);
        var analysis = WheelAnalyzer.Analyze(build, profile: null);
        var corrections = CorrectionAdvisor.EstimateForSide(build, WheelSide.Right, analysis.Right, spokeLengthMm: 260, thinSectionDiameterMm: 2.0);

        var plan = BalancePlanner.Plan(build, analysis, profile: null, leftCorrections: null, rightCorrections: corrections);

        var step = Assert.Single(plan.Steps);
        Assert.NotNull(step.TurnEstimate);
        Assert.Equal(CorrectionDirection.Tighten, step.TurnEstimate.Direction);
    }

    [Fact]
    public void PartlyEnteredSide_CountsOnlyWhatsEntered()
    {
        var build = KgfBuild(BuildMode.Simple, 16, [100, null, 100, null, null, null, null, null]);

        var plan = PlanFor(build);

        Assert.Equal(2, plan.Right.Entered);
        Assert.False(plan.Right.AllEntered);
        Assert.Equal(BalanceAction.NotEntered, plan.Right.Spokes[1].Action);
        Assert.Equal(0, plan.Left.Entered);
        Assert.True(plan.AnyEntered);
    }

    [Fact]
    public void NothingEntered_GivesAnEmptyPlan()
    {
        var plan = PlanFor(new SpokeBuild { Mode = BuildMode.Simple, EntryMode = EntryMode.DirectKgf });

        Assert.False(plan.AnyEntered);
        Assert.Empty(plan.Steps);
        Assert.Null(plan.Right.TargetKgf);
    }

    [Fact]
    public void SlackAdvisory_CarriesItsFigures_ForPlainWording()
    {
        var build = KgfBuild(BuildMode.Simple, 16, [100, 100, 100, 100, 100, 100, 100, 10]);

        var advisories = WheelAdvisor.GetAdvisories(build, WheelAnalyzer.Analyze(build, null));

        var slack = Assert.Single(advisories, a => a.Code == "slack-spoke");
        Assert.Equal(10.0, slack.Figures?.Kgf);
        Assert.Equal(build.SlackThresholdFraction, slack.Figures?.Fraction);
    }

    [Theory]
    [InlineData(0.25, "¼ turn")]
    [InlineData(1.0, "1 turn")]
    [InlineData(1.5, "1½ turns")]
    [InlineData(-0.5, "½ turn")]
    [InlineData(0.0, "0 turns")]
    public void FormatAmount_ReadsLikeAWrench(double turns, string expected)
    {
        Assert.Equal(expected, TurnFormatter.FormatAmount(turns));
    }
}
