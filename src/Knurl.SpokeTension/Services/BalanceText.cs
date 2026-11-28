using Knurl.SpokeTension.Core.Balance;
using Knurl.SpokeTension.Core.Correction;
using Knurl.SpokeTension.Core.Domain;
using Knurl.SpokeTension.Core.Text;

namespace Knurl.SpokeTension.Services;

/// <summary>Plain-English wording for a <see cref="BalancePlan"/>: one line per side, one
/// instruction per spoke that needs work.</summary>
public static class BalanceText
{
    public static string SideSummary(SideBalance side, WheelType wheelType, double varianceFraction)
    {
        ArgumentNullException.ThrowIfNull(side);

        string label = WheelSideLabels.For(wheelType, side.Side);
        if (side.Entered == 0) return $"{label}: no readings yet.";

        string reference = side.TargetBasis == CorrectionTargetBasis.TargetWindowMidpoint
            ? "the middle of its target tension"
            : "the side's average";
        string band = $"within ±{Percent.Of(varianceFraction)} of {reference}";
        string progress = side.AllEntered ? "" : $" {side.Entered} of {side.SpokeCount} spokes entered so far.";

        if (side.NeedingWork == 0)
        {
            return side.AllEntered
                ? $"{label}: all {side.SpokeCount} spokes are even ({band}) - nothing to adjust."
                : $"{label}: every spoke entered is even ({band}).{progress}";
        }

        var work = new List<string>();
        if (side.Tighten > 0) work.Add($"{side.Tighten} {(side.Tighten == 1 ? "needs" : "need")} tightening");
        if (side.Loosen > 0) work.Add($"{side.Loosen} {(side.Loosen == 1 ? "needs" : "need")} loosening");
        if (side.CheckReading > 0) work.Add($"{side.CheckReading} {(side.CheckReading == 1 ? "reading needs" : "readings need")} checking");

        return $"{label}: {side.Ok} of {side.Entered} spokes are even ({band}); {JoinNaturally(work)}.{progress}";
    }

    public static string Step(SpokeInstruction step, WheelType wheelType, double suggestedTurnStep)
    {
        ArgumentNullException.ThrowIfNull(step);

        string where = $"{WheelSideLabels.For(wheelType, step.Side)}, spoke {step.SpokeIndex}";

        if (step.Action == BalanceAction.CheckReading)
            return $"{where}: check this reading before turning anything. It's off your meter's chart for the chosen spoke type, or no spoke type is chosen. Measure it again and make sure the spoke type matches your spokes.";

        if (step.Action is not (BalanceAction.Tighten or BalanceAction.Loosen))
            return $"{where}: leave it.";

        string verb = step.Action == BalanceAction.Tighten ? "tighten" : "loosen";
        string aim;
        if (step.CurrentReading is double current && step.TargetReading is double target)
        {
            aim = current != target
                ? $"meter reads {current:0.#} - {verb} until it reads about {target:0.#}."
                : $"{verb} it slightly - it's close, less than half a mark on your meter.";
        }
        else if (step.CurrentKgf is double currentKgf && step.TargetKgf is double targetKgf)
        {
            aim = $"{currentKgf:F0} kgf - {verb} to about {targetKgf:F0} kgf.";
        }
        else
        {
            aim = $"{verb} it.";
        }

        string turns = step.TurnEstimate?.Turns is double estimate && estimate != 0
            ? $" Roughly {TurnFormatter.FormatAmount(estimate)}, then re-measure."
            : $" Turn at most {TurnFormatter.FormatAmount(suggestedTurnStep)} at a time, then re-measure.";

        return $"{where}: {aim}{turns}";
    }

    private static string JoinNaturally(IReadOnlyList<string> parts) => parts.Count switch
    {
        0 => "",
        1 => parts[0],
        _ => $"{string.Join(", ", parts.Take(parts.Count - 1))} and {parts[^1]}",
    };
}
