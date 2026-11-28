using Knurl.SpokeTension.Core.Analysis;
using Knurl.SpokeTension.Core.Balance;
using Knurl.SpokeTension.Core.Domain;
using Knurl.SpokeTension.Core.Profiles;
using Knurl.SpokeTension.Services;

namespace Knurl.SpokeTension.Tests.Services;

/// <summary>The plain-language layer: side names, advisory wording, and balance instructions.</summary>
public class PlainTextTests
{
    [Fact]
    public void SideLabels_ArePlain_WithTheTradeTermOnlyOnRequest()
    {
        Assert.Equal("Gear side", WheelSideLabels.For(WheelType.Rear, WheelSide.Right));
        Assert.Equal("Gear side (drive)", WheelSideLabels.For(WheelType.Rear, WheelSide.Right, withTechnical: true));
        Assert.Equal("Non-disc side (non-rotor)", WheelSideLabels.For(WheelType.FrontDisc, WheelSide.Left, withTechnical: true));
        Assert.Equal("Side A", WheelSideLabels.For(WheelType.FrontRimBrake, WheelSide.Left, withTechnical: true));
    }

    [Fact]
    public void AdvisoryText_UsesHubRelativeNames_AndNoJargon()
    {
        var build = new SpokeBuild { Mode = BuildMode.Simple, SpokeCount = 16, EntryMode = EntryMode.DirectKgf };
        build.Right.Readings.AddRange([100, 100, 100, 100, 100, 100, 100, 10]);
        var analysis = WheelAnalyzer.Analyze(build, null);
        var slack = WheelAdvisor.GetAdvisories(build, analysis).Single(a => a.Code == "slack-spoke");

        string text = AdvisoryText.For(slack, WheelType.Rear);

        Assert.StartsWith("Gear side, spoke 8 is very loose", text);
        Assert.DoesNotContain("Right", text);
        Assert.DoesNotContain("mean", text);
        Assert.DoesNotContain("standard deviation", text);
    }

    [Fact]
    public void AdvisoryText_DishWarning_NamesBothSidesPlainly()
    {
        var advisory = new Advisory(AdvisorySeverity.Warning, "dish-divergence", "technical", null, null,
            new AdvisoryFigures { MeasuredPercent = 80, ExpectedPercent = 55, Fraction = 0.1 });

        string text = AdvisoryText.For(advisory, WheelType.Rear);

        Assert.Contains("Non-gear side is 80% of Gear side", text);
        Assert.Contains("rim may not be centred over the hub", text);
        Assert.DoesNotContain("left", text, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void AdvisoryText_UnknownCode_FallsBackToCoresMessage()
    {
        var advisory = new Advisory(AdvisorySeverity.Info, "something-new", "Core's own words.", null, null);

        Assert.Equal("Core's own words.", AdvisoryText.For(advisory, WheelType.Rear));
    }

    [Fact]
    public void SideSummary_CountsWhatNeedsDoing()
    {
        var build = new SpokeBuild { Mode = BuildMode.Simple, SpokeCount = 16, EntryMode = EntryMode.DirectKgf, Variance = VarianceTolerance.Fifteen };
        build.Right.Readings.AddRange([100, 100, 100, 100, 100, 100, 120, 70]);
        var plan = BalancePlanner.Plan(build, WheelAnalyzer.Analyze(build, null), null);

        string text = BalanceText.SideSummary(plan.Right, WheelType.Rear, 0.15);

        Assert.Equal("Gear side: 6 of 8 spokes are even (within ±15% of the side's average); 1 needs tightening and 1 needs loosening.", text);
    }

    [Fact]
    public void SideSummary_AllEven_SaysNothingToAdjust()
    {
        var build = new SpokeBuild { Mode = BuildMode.Simple, SpokeCount = 16, EntryMode = EntryMode.DirectKgf };
        build.Left.Readings.AddRange(Enumerable.Repeat<double?>(60.0, 8));
        var plan = BalancePlanner.Plan(build, WheelAnalyzer.Analyze(build, null), null);

        Assert.Equal(
            "Non-gear side: all 8 spokes are even (within ±15% of the side's average) - nothing to adjust.",
            BalanceText.SideSummary(plan.Left, WheelType.Rear, 0.15));
    }

    [Fact]
    public void Step_InMeterMode_SaysWhatNumberToAimFor()
    {
        var profile = new SpokeProfile
        {
            Id = "test",
            DisplayName = "Test",
            Description = "Test profile",
            CalibrationPoints = [new CalibrationPoint(10, 50), new CalibrationPoint(20, 100), new CalibrationPoint(30, 150)],
        };
        var build = new SpokeBuild { Mode = BuildMode.Simple, SpokeCount = 8, EntryMode = EntryMode.MeterReading };
        build.Right.Readings.AddRange([20, 20, 20, 14]);
        var plan = BalancePlanner.Plan(build, WheelAnalyzer.Analyze(build, profile), profile);

        string text = BalanceText.Step(plan.Steps.Single(), WheelType.Rear, suggestedTurnStep: 0.25);

        Assert.Equal("Gear side, spoke 4: meter reads 14 - tighten until it reads about 18.5. Turn at most ¼ turn at a time, then re-measure.", text);
    }

    [Fact]
    public void Step_InKgfMode_SaysWhatTensionToAimFor()
    {
        var build = new SpokeBuild { Mode = BuildMode.Simple, SpokeCount = 16, EntryMode = EntryMode.DirectKgf };
        build.Right.Readings.AddRange([100, 100, 100, 100, 100, 100, 100, 130]);
        var plan = BalancePlanner.Plan(build, WheelAnalyzer.Analyze(build, null), null);

        string text = BalanceText.Step(plan.Steps.Single(), WheelType.FrontDisc, suggestedTurnStep: 0.25);

        Assert.Equal("Disc side, spoke 8: 130 kgf - loosen to about 104 kgf. Turn at most ¼ turn at a time, then re-measure.", text);
    }
}
