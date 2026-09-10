using Knurl.SpokeTension.Core.Domain;

namespace Knurl.SpokeTension.Core.Correction;

/// <summary>
/// An estimated nipple-turn correction for one spoke, rounded to the nearest eighth-turn.
/// Always an estimate - see docs/wheel-theory.md's nipple-rotation section.
/// </summary>
public sealed record SpokeCorrection(
    int SpokeIndex,
    WheelSide Side,
    bool IsAvailable,
    double? Turns,
    CorrectionDirection Direction,
    string? Display,
    string? UnavailableReason,
    CorrectionUnavailableReason? UnavailableReasonCode,
    CorrectionTargetBasis? Basis)
{
    public static SpokeCorrection Unavailable(int spokeIndex, WheelSide side, CorrectionUnavailableReason reasonCode, string reason) =>
        new(spokeIndex, side, false, null, CorrectionDirection.None, null, reason, reasonCode, null);
}
