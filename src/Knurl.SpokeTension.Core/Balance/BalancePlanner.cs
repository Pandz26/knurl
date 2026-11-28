using Knurl.SpokeTension.Core.Analysis;
using Knurl.SpokeTension.Core.Conversion;
using Knurl.SpokeTension.Core.Correction;
using Knurl.SpokeTension.Core.Domain;
using Knurl.SpokeTension.Core.Profiles;

namespace Knurl.SpokeTension.Core.Balance;

/// <summary>
/// Turns an analysis into plain instructions: for each spoke, tighten, loosen, or leave it, and
/// what to aim for. Each side aims at <see cref="CorrectionAdvisor.ResolveTarget"/> - its own
/// average in Simple mode, or when it's inside its target window; otherwise its window's midpoint.
/// A spoke is left alone when it's within the build's variance tolerance of that target, which is
/// the same band the pass/fail status uses when the target is the side's average. No threshold of
/// its own lives here.
/// </summary>
public static class BalancePlanner
{
    public static BalancePlan Plan(
        SpokeBuild build,
        WheelAnalysis analysis,
        SpokeProfile? profile,
        IReadOnlyList<SpokeCorrection>? leftCorrections = null,
        IReadOnlyList<SpokeCorrection>? rightCorrections = null)
    {
        ArgumentNullException.ThrowIfNull(build);
        ArgumentNullException.ThrowIfNull(analysis);

        var meterProfile = build.EntryMode == EntryMode.MeterReading ? profile : null;
        var left = PlanSide(build, WheelSide.Left, build.Left, analysis.Left, meterProfile, leftCorrections);
        var right = PlanSide(build, WheelSide.Right, build.Right, analysis.Right, meterProfile, rightCorrections);

        // Unreadable spokes first (nothing else on that side means much until they're sorted), then
        // the furthest-off spokes, since they move the side's average the most.
        var steps = left.Spokes.Concat(right.Spokes)
            .Where(s => s.Action is BalanceAction.Tighten or BalanceAction.Loosen or BalanceAction.CheckReading)
            .OrderBy(s => s.Action == BalanceAction.CheckReading ? 0 : 1)
            .ThenByDescending(s => Math.Abs(s.DeviationFraction ?? 0))
            .ThenBy(s => s.Side)
            .ThenBy(s => s.SpokeIndex)
            .ToList();

        return new BalancePlan(left, right, steps);
    }

    private static SideBalance PlanSide(
        SpokeBuild build,
        WheelSide side,
        SpokeSide spokeSide,
        SideAnalysis sideAnalysis,
        SpokeProfile? meterProfile,
        IReadOnlyList<SpokeCorrection>? corrections)
    {
        double? targetKgf = null;
        CorrectionTargetBasis? basis = null;
        double? okLow = null;
        double? okHigh = null;
        double? targetReading = null;

        if (sideAnalysis.SampleCount > 0 && sideAnalysis.MeanKgf > 0)
        {
            var (target, targetBasis) = CorrectionAdvisor.ResolveTarget(sideAnalysis);
            double fraction = build.Variance.ToFraction();
            targetKgf = target;
            basis = targetBasis;
            okLow = target * (1 - fraction);
            okHigh = target * (1 + fraction);

            if (meterProfile is not null && TensionConverter.ToReading(meterProfile, target) is { IsOk: true } reading)
                targetReading = TensionConverter.RoundToReadingStep(reading.Value);
        }

        var spokes = new List<SpokeInstruction>(sideAnalysis.Spokes.Count);
        int ok = 0, tighten = 0, loosen = 0, check = 0, entered = 0;

        foreach (var spoke in sideAnalysis.Spokes)
        {
            int i = spoke.Index - 1;
            double? rawReading = i < spokeSide.Readings.Count ? spokeSide.Readings[i] : null;
            double? currentReading = meterProfile is not null ? rawReading : null;

            if (spoke.Status == SpokeStatus.Empty)
            {
                spokes.Add(new SpokeInstruction(side, spoke.Index, BalanceAction.NotEntered, null, null, null, null, null, null));
                continue;
            }

            entered++;

            if (spoke.Kgf is not double kgf || targetKgf is not double t)
            {
                check++;
                spokes.Add(new SpokeInstruction(side, spoke.Index, BalanceAction.CheckReading, null, targetKgf, currentReading, targetReading, null, null));
                continue;
            }

            double deviation = (kgf - t) / t;
            BalanceAction action = kgf < okLow ? BalanceAction.Tighten
                : kgf > okHigh ? BalanceAction.Loosen
                : BalanceAction.Ok;

            switch (action)
            {
                case BalanceAction.Ok: ok++; break;
                case BalanceAction.Tighten: tighten++; break;
                case BalanceAction.Loosen: loosen++; break;
            }

            SpokeCorrection? estimate = null;
            if (action != BalanceAction.Ok
                && corrections?.FirstOrDefault(c => c.SpokeIndex == spoke.Index) is { IsAvailable: true } correction
                && correction.Direction == (action == BalanceAction.Tighten ? CorrectionDirection.Tighten : CorrectionDirection.Loosen))
            {
                estimate = correction;
            }

            spokes.Add(new SpokeInstruction(side, spoke.Index, action, kgf, t, currentReading, targetReading, deviation, estimate));
        }

        return new SideBalance(side, sideAnalysis.Spokes.Count, entered, ok, tighten, loosen, check, targetKgf, basis, okLow, okHigh, spokes);
    }
}
