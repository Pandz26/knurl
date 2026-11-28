using Knurl.SpokeTension.Core.Correction;
using Knurl.SpokeTension.Core.Domain;

namespace Knurl.SpokeTension.Core.Balance;

/// <summary>What a builder should do to one spoke.</summary>
public enum BalanceAction
{
    /// <summary>No reading entered yet.</summary>
    NotEntered,

    /// <summary>Within the side's OK range around its target - leave it.</summary>
    Ok,

    Tighten,
    Loosen,

    /// <summary>The reading couldn't be converted (off the meter's chart, or no spoke type) - the
    /// reading or the chosen spoke type needs checking before anything is turned.</summary>
    CheckReading,
}

/// <summary>
/// One spoke's instruction. Target and current values are given both in kgf and - in meter-reading
/// mode, when the conversion table covers them - in the meter's own units, so the builder can be
/// told what number to watch for on the tool they're actually holding.
/// </summary>
public sealed record SpokeInstruction(
    WheelSide Side,
    int SpokeIndex,
    BalanceAction Action,
    double? CurrentKgf,
    double? TargetKgf,
    double? CurrentReading,
    double? TargetReading,
    double? DeviationFraction,
    SpokeCorrection? TurnEstimate);

/// <summary>One side's balance at a glance.</summary>
public sealed record SideBalance(
    WheelSide Side,
    int SpokeCount,
    int Entered,
    int Ok,
    int Tighten,
    int Loosen,
    int CheckReading,
    double? TargetKgf,
    CorrectionTargetBasis? TargetBasis,
    double? OkLowKgf,
    double? OkHighKgf,
    IReadOnlyList<SpokeInstruction> Spokes)
{
    public bool AllEntered => Entered == SpokeCount;
    public int NeedingWork => Tighten + Loosen + CheckReading;
}

/// <summary>Both sides' balance, plus every spoke that needs work in the order to work on it.</summary>
public sealed record BalancePlan(SideBalance Left, SideBalance Right, IReadOnlyList<SpokeInstruction> Steps)
{
    public SideBalance For(WheelSide side) => side == WheelSide.Left ? Left : Right;

    public bool AnyEntered => Left.Entered > 0 || Right.Entered > 0;
}
