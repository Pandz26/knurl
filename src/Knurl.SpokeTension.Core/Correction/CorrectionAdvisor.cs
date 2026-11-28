using Knurl.SpokeTension.Core.Analysis;
using Knurl.SpokeTension.Core.Domain;

namespace Knurl.SpokeTension.Core.Correction;

/// <summary>
/// Estimates the nipple-turn correction to bring a spoke to its side's resolved target tension,
/// from ΔT ≈ (A·E/L)·Δx (Hooke's law for the spoke as an elastic rod), scaled by a real-world
/// efficiency factor since actual tension change per turn is consistently smaller than the ideal
/// -elastic model predicts (spoke bedding, elbow seating, rim deflection, thread compliance -
/// see docs/wheel-theory.md). Always an estimate; never treat the output as exact.
/// </summary>
public static class CorrectionAdvisor
{
    /// <summary>Stainless spoke wire, as specified for this model - not measured per build.</summary>
    public const double SteelYoungsModulusNPerMm2 = 200_000; // 200 GPa

    public const double KgfToNewtons = 9.80665;
    public const double MmPerInch = 25.4;

    /// <summary>
    /// Decides what a side's spoke corrections should aim for. Correcting every spoke toward the
    /// side's own mean would leave a systematically under- or over-tensioned side exactly where it
    /// started, so: if the mean already sits inside the selected target window, corrections even
    /// the side out around that mean; otherwise they aim at the window's midpoint, pulling the
    /// whole side toward it. The window is the side's own resolved window
    /// (<see cref="SideAnalysis.TargetWindow"/>), never the other side's; a side with no window is
    /// only evened out around its mean.
    /// </summary>
    public static (double TargetKgf, CorrectionTargetBasis Basis) ResolveTarget(SideAnalysis sideAnalysis)
    {
        ArgumentNullException.ThrowIfNull(sideAnalysis);

        if (!sideAnalysis.IsMeanOutsideTargetWindow || sideAnalysis.TargetWindow is not { } target)
            return (sideAnalysis.MeanKgf, CorrectionTargetBasis.SideMean);

        return (target.Window.Midpoint(), CorrectionTargetBasis.TargetWindowMidpoint);
    }

    public static SpokeCorrection Estimate(
        int spokeIndex,
        WheelSide side,
        double currentKgf,
        double targetKgf,
        double? spokeLengthMm,
        double? thinSectionDiameterMm,
        double threadPitchTpi,
        double efficiency,
        CorrectionTargetBasis basis)
    {
        if (threadPitchTpi <= 0) throw new ArgumentOutOfRangeException(nameof(threadPitchTpi), threadPitchTpi, "Thread pitch must be positive.");
        if (efficiency <= 0) throw new ArgumentOutOfRangeException(nameof(efficiency), efficiency, "Efficiency factor must be positive.");

        if (spokeLengthMm is not double lengthMm)
            return SpokeCorrection.Unavailable(spokeIndex, side, CorrectionUnavailableReason.MissingGeometry, "Needs hub and rim geometry to compute spoke length.");

        if (thinSectionDiameterMm is not double diameterMm)
            return SpokeCorrection.Unavailable(spokeIndex, side, CorrectionUnavailableReason.MissingThinSectionDiameter, "Needs the spoke profile's thin-section diameter.");

        double deltaTNewtons = (targetKgf - currentKgf) * KgfToNewtons;
        double radiusMm = diameterMm / 2.0;
        double areaMm2 = Math.PI * radiusMm * radiusMm;
        double stiffnessNPerMm = areaMm2 * SteelYoungsModulusNPerMm2 / lengthMm; // A·E/L

        double idealDeltaXMm = deltaTNewtons / stiffnessNPerMm;
        double physicalDeltaXMm = idealDeltaXMm / efficiency; // real turns need to be larger than ideal
        double pitchMmPerTurn = MmPerInch / threadPitchTpi;
        double rawTurns = physicalDeltaXMm / pitchMmPerTurn;

        var (rounded, direction, display) = TurnFormatter.Format(rawTurns);
        return new SpokeCorrection(spokeIndex, side, true, rounded, direction, display, null, null, basis);
    }

    /// <summary>Estimates corrections for every spoke on one side, targeting the resolved target
    /// (see <see cref="ResolveTarget"/>) - the side's own mean if it's within the target window,
    /// otherwise the window's midpoint.</summary>
    public static IReadOnlyList<SpokeCorrection> EstimateForSide(
        SpokeBuild build,
        WheelSide side,
        SideAnalysis sideAnalysis,
        double? spokeLengthMm,
        double? thinSectionDiameterMm)
    {
        ArgumentNullException.ThrowIfNull(build);
        ArgumentNullException.ThrowIfNull(sideAnalysis);

        var (targetKgf, basis) = ResolveTarget(sideAnalysis);

        var results = new List<SpokeCorrection>(sideAnalysis.Spokes.Count);
        foreach (var spoke in sideAnalysis.Spokes)
        {
            if (spoke.Kgf is not double currentKgf || sideAnalysis.SampleCount == 0)
            {
                results.Add(SpokeCorrection.Unavailable(spoke.Index, side, CorrectionUnavailableReason.NoReading, "No reading for this spoke."));
                continue;
            }

            results.Add(Estimate(
                spoke.Index,
                side,
                currentKgf,
                targetKgf,
                spokeLengthMm,
                thinSectionDiameterMm,
                build.ThreadPitchTpi,
                build.CorrectionEfficiency,
                basis));
        }

        return results;
    }
}
