using Knurl.SpokeTension.Core.Domain;
using Knurl.SpokeTension.Core.Geometry;
using Knurl.SpokeTension.Core.Text;

namespace Knurl.SpokeTension.Core.Analysis;

/// <summary>
/// Surfaces guardrails and observations as distinct, differently-weighted advisories rather than
/// one generic "out of tolerance" message. See docs/wheel-theory.md for the reasoning behind each
/// check; every threshold consumed here comes from <see cref="SpokeBuild"/>, never hard-coded.
/// </summary>
public static class WheelAdvisor
{
    public static IReadOnlyList<Advisory> GetAdvisories(SpokeBuild build, WheelAnalysis analysis)
    {
        ArgumentNullException.ThrowIfNull(build);
        ArgumentNullException.ThrowIfNull(analysis);

        var advisories = new List<Advisory>();

        AddMaxTensionDangers(advisories, build, WheelSide.Left, analysis.Left);
        AddMaxTensionDangers(advisories, build, WheelSide.Right, analysis.Right);

        AddSlackDangers(advisories, build, WheelSide.Left, analysis.Left);
        AddSlackDangers(advisories, build, WheelSide.Right, analysis.Right);

        AddMeterRangeAdvisories(advisories, WheelSide.Left, analysis.Left);
        AddMeterRangeAdvisories(advisories, WheelSide.Right, analysis.Right);

        AddDishDivergenceWarning(advisories, build, analysis);

        AddTargetWindowWarning(advisories, WheelSide.Left, analysis.Left);
        AddTargetWindowWarning(advisories, WheelSide.Right, analysis.Right);

        AddMissingTargetWindowInfo(advisories, build, WheelSide.Left, analysis.Left);
        AddMissingTargetWindowInfo(advisories, build, WheelSide.Right, analysis.Right);

        AddStdDevInfo(advisories, build, WheelSide.Left, analysis.Left);
        AddStdDevInfo(advisories, build, WheelSide.Right, analysis.Right);

        AddPartialSideInfo(advisories, build, WheelSide.Left, analysis.Left);
        AddPartialSideInfo(advisories, build, WheelSide.Right, analysis.Right);

        return advisories;
    }

    private static void AddMaxTensionDangers(List<Advisory> advisories, SpokeBuild build, WheelSide side, SideAnalysis sideAnalysis)
    {
        if (build.Rim?.MaxSpokeTensionKgf is not double maxKgf) return;

        foreach (var spoke in sideAnalysis.Spokes)
        {
            if (spoke.Kgf is not double kgf || kgf < maxKgf) continue;

            advisories.Add(new Advisory(
                AdvisorySeverity.Danger,
                "max-tension-exceeded",
                $"Spoke {spoke.Index} is at {kgf:F1} kgf, at or above the rim's stated maximum of {maxKgf:F1} kgf.",
                side,
                spoke.Index,
                new AdvisoryFigures { Kgf = kgf, ReferenceKgf = maxKgf }));
        }
    }

    private static void AddSlackDangers(List<Advisory> advisories, SpokeBuild build, WheelSide side, SideAnalysis sideAnalysis)
    {
        if (sideAnalysis.SampleCount == 0 || sideAnalysis.MeanKgf <= 0) return;

        double slackThreshold = sideAnalysis.MeanKgf * build.SlackThresholdFraction;

        foreach (var spoke in sideAnalysis.Spokes)
        {
            if (spoke.Kgf is not double kgf || kgf >= slackThreshold) continue;

            advisories.Add(new Advisory(
                AdvisorySeverity.Danger,
                "slack-spoke",
                $"Spoke {spoke.Index} is at {kgf:F1} kgf - below {Percent.Of(build.SlackThresholdFraction)} of this side's mean ({sideAnalysis.MeanKgf:F1} kgf). Treat as effectively slack and a fatigue risk regardless of standard deviation.",
                side,
                spoke.Index,
                new AdvisoryFigures { Kgf = kgf, ReferenceKgf = sideAnalysis.MeanKgf, Fraction = build.SlackThresholdFraction }));
        }
    }

    /// <summary>
    /// A reading that falls outside the selected profile's calibrated range means something is
    /// wrong upstream of the number itself, not just that the spoke is over- or under-tensioned -
    /// surface the likely causes in the order worth checking them, per docs/spoke-tension.md.
    /// </summary>
    private static void AddMeterRangeAdvisories(List<Advisory> advisories, WheelSide side, SideAnalysis sideAnalysis)
    {
        foreach (var spoke in sideAnalysis.Spokes)
        {
            switch (spoke.Status)
            {
                case SpokeStatus.AboveMeterRange:
                    advisories.Add(new Advisory(
                        AdvisorySeverity.Warning,
                        "meter-range-above",
                        $"Spoke {spoke.Index}'s reading is above this profile's measurable range. Most likely, in order: the wrong gauge profile is selected, a butted spoke was read on the wrong column, or the spoke is genuinely over-tensioned.",
                        side,
                        spoke.Index));
                    break;
                case SpokeStatus.BelowMeterRange:
                    advisories.Add(new Advisory(
                        AdvisorySeverity.Warning,
                        "meter-range-below",
                        $"Spoke {spoke.Index}'s reading is below this profile's measurable range - most likely a slack spoke, or the wrong gauge profile selected.",
                        side,
                        spoke.Index));
                    break;
            }
        }
    }

    private static void AddDishDivergenceWarning(List<Advisory> advisories, SpokeBuild build, WheelAnalysis analysis)
    {
        if (build.Hub is not { } hub) return;
        if (analysis.LeftToRightRatioPercent is not double measured) return;

        // A partial side's mean can drift far from its true value by chance. Require both sides
        // fully entered before treating the ratio as meaningful enough to warn on.
        if (analysis.Left.SampleCount < build.SpokeCountPerSide || analysis.Right.SampleCount < build.SpokeCountPerSide) return;

        double expected;
        try
        {
            expected = DishCalculator.ExpectedLeftToRightRatioPercent(hub);
        }
        catch (ArgumentException)
        {
            return; // malformed hub geometry (e.g. zero offset) - nothing sensible to compare against
        }

        double divergence = DishCalculator.DivergenceFraction(measured, expected);
        if (divergence <= build.DishDivergenceThresholdFraction) return;

        advisories.Add(new Advisory(
            AdvisorySeverity.Warning,
            "dish-divergence",
            $"Measured left/right tension ratio ({measured:F1}%) diverges from the geometric prediction from hub flange offsets ({expected:F1}%) by more than {Percent.Of(build.DishDivergenceThresholdFraction)} - this suggests a dish error (the rim isn't centred over the hub).",
            null,
            null,
            new AdvisoryFigures { MeasuredPercent = measured, ExpectedPercent = expected, Fraction = build.DishDivergenceThresholdFraction }));
    }

    private static void AddTargetWindowWarning(List<Advisory> advisories, WheelSide side, SideAnalysis sideAnalysis)
    {
        if (sideAnalysis.SampleCount == 0 || !sideAnalysis.IsMeanOutsideTargetWindow) return;
        if (sideAnalysis.TargetWindow is not { } target) return;

        string basis = target.Basis == TargetWindowBasis.DerivedFromDish
            ? ", derived from the other side's window and the hub's flange offsets"
            : "";

        advisories.Add(new Advisory(
            AdvisorySeverity.Warning,
            "outside-target-window",
            $"Mean tension ({sideAnalysis.MeanKgf:F1} kgf) is outside this side's target window ({target.Window.MinKgf:F0}-{target.Window.MaxKgf:F0} kgf{basis}).",
            side,
            null,
            new AdvisoryFigures { Kgf = sideAnalysis.MeanKgf, Window = target.Window, WindowBasis = target.Basis }));
    }

    /// <summary>A side with readings but no target window only gets evened out around its own mean -
    /// say so, and say what would give it a window.</summary>
    private static void AddMissingTargetWindowInfo(List<Advisory> advisories, SpokeBuild build, WheelSide side, SideAnalysis sideAnalysis)
    {
        if (sideAnalysis.SampleCount == 0 || sideAnalysis.TargetWindow is not null) return;

        // Simple mode deliberately has no windows - nothing to point out.
        if (build.Mode == BuildMode.Simple) return;

        string how = build.DerivedTargetWindowSide == side
            ? "Enter the hub's flange offsets so it can be derived from the other side's window, or enter one for this side directly."
            : "Enter one for this side if you want its overall level checked.";

        advisories.Add(new Advisory(
            AdvisorySeverity.Info,
            "no-target-window",
            $"No target window for this side yet - its corrections only even it out around its own mean. {how}",
            side,
            null,
            new AdvisoryFigures { WindowWouldBeDerived = build.DerivedTargetWindowSide == side }));
    }

    private static void AddStdDevInfo(List<Advisory> advisories, SpokeBuild build, WheelSide side, SideAnalysis sideAnalysis)
    {
        if (sideAnalysis.SampleCount < 2 || sideAnalysis.MeanKgf <= 0) return;

        double coefficientOfVariation = sideAnalysis.StdDevKgf / sideAnalysis.MeanKgf;
        if (coefficientOfVariation <= build.StdDevGoodThresholdFraction) return;

        string qualifier = coefficientOfVariation <= build.StdDevAcceptableThresholdFraction
            ? $"within the ±{Percent.Of(build.StdDevAcceptableThresholdFraction)} range generally considered acceptable, but not tight"
            : $"beyond the ±{Percent.Of(build.StdDevAcceptableThresholdFraction)} range generally considered acceptable - tension is uneven across this side";

        advisories.Add(new Advisory(
            AdvisorySeverity.Info,
            "stddev-elevated",
            $"Standard deviation is {Percent.Of(coefficientOfVariation)} of the mean - {qualifier}. As a rule of thumb, ±{Percent.Of(build.StdDevGoodThresholdFraction)} is a well-built wheel.",
            side,
            null,
            new AdvisoryFigures
            {
                Fraction = coefficientOfVariation,
                GoodFraction = build.StdDevGoodThresholdFraction,
                AcceptableFraction = build.StdDevAcceptableThresholdFraction,
            }));
    }

    private static void AddPartialSideInfo(List<Advisory> advisories, SpokeBuild build, WheelSide side, SideAnalysis sideAnalysis)
    {
        if (sideAnalysis.SampleCount == 0 || sideAnalysis.SampleCount >= build.SpokeCountPerSide) return;

        advisories.Add(new Advisory(
            AdvisorySeverity.Info,
            "partial-side",
            $"{sideAnalysis.SampleCount} of {build.SpokeCountPerSide} spokes entered - statistics are provisional.",
            side,
            null,
            new AdvisoryFigures { Count = sideAnalysis.SampleCount, Total = build.SpokeCountPerSide }));
    }
}
