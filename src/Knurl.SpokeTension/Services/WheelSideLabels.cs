using Knurl.SpokeTension.Core.Domain;

namespace Knurl.SpokeTension.Services;

/// <summary>
/// Presentation-only labels for a build's two sides. A wheelbuilder orients by what's attached to
/// the hub, not by which way they're facing the truing stand, so the UI never shows the raw
/// WheelSide.Left/Right names directly — those stay simple, side-agnostic storage buckets in Core
/// (SpokeBuild.Left/Right, HubGeometry's two offsets, and so on all pair up with them consistently
/// regardless of what this class calls them). This is the only place that vocabulary lives.
/// </summary>
public static class WheelSideLabels
{
    public static string For(WheelType wheelType, WheelSide side) => wheelType switch
    {
        WheelType.Rear => side == WheelSide.Left ? "Non-drive" : "Drive",
        WheelType.FrontDisc => side == WheelSide.Left ? "Non-rotor" : "Rotor",
        WheelType.FrontRimBrake => side == WheelSide.Left ? "Side A" : "Side B",
        _ => throw new ArgumentOutOfRangeException(nameof(wheelType), wheelType, "Unknown wheel type."),
    };

    public static string DisplayName(WheelType wheelType) => wheelType switch
    {
        WheelType.Rear => "Rear",
        WheelType.FrontDisc => "Front (disc brake)",
        WheelType.FrontRimBrake => "Front (rim brake)",
        _ => throw new ArgumentOutOfRangeException(nameof(wheelType), wheelType, "Unknown wheel type."),
    };

    /// <summary>An explanatory note for wheel types where the two sides aren't expected to differ —
    /// null when there's nothing extra to say.</summary>
    public static string? SymmetryNote(WheelType wheelType) => wheelType == WheelType.FrontRimBrake
        ? "This hub is symmetric — equal tension on both sides is expected, unlike a rear or disc hub."
        : null;
}
