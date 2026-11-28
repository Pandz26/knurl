namespace Knurl.SpokeTension.Core.Domain;

/// <summary>How much a build is checked against. Saved with the build.</summary>
public enum BuildMode
{
    /// <summary>Balance only: each side is evened out around its own average. Target tension
    /// windows are not applied, so this can't tell whether the wheel as a whole is too loose or
    /// too tight - only whether its spokes are even.</summary>
    Simple,

    /// <summary>Everything: balance plus each side's target tension window.</summary>
    Advanced,
}
