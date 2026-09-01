namespace Knurl.SpokeTension.Core.Correction;

/// <summary>
/// What a correction estimate is aiming for. Correcting every spoke toward the side's own mean
/// would leave a systematically under- or over-tensioned side exactly where it started — so when
/// the mean itself sits outside the selected target window, corrections aim at the window's
/// midpoint instead, and this records which one was used.
/// </summary>
public enum CorrectionTargetBasis
{
    /// <summary>The side's mean is inside the target window — corrections even the side out around it.</summary>
    SideMean,

    /// <summary>The side's mean is outside the target window — corrections aim at the window's
    /// midpoint, tightening or loosening the whole side toward it.</summary>
    TargetWindowMidpoint,
}
