namespace Knurl.SpokeTension.Core.Correction;

/// <summary>
/// Why a correction estimate isn't available for a spoke. A structured code (rather than just the
/// free-text <see cref="SpokeCorrection.UnavailableReason"/>) lets the UI show a short, reliable
/// label or badge instead of a bare dash that would otherwise look identical to "no adjustment
/// needed" - see <see cref="TurnFormatter.Format"/>, whose zero-turns case renders very differently
/// on purpose.
/// </summary>
public enum CorrectionUnavailableReason
{
    /// <summary>No reading has been entered for this spoke yet.</summary>
    NoReading,

    /// <summary>Spoke length couldn't be computed - hub and/or rim geometry is missing from the build.</summary>
    MissingGeometry,

    /// <summary>The selected spoke profile doesn't have a known thin-section diameter.</summary>
    MissingThinSectionDiameter,
}
