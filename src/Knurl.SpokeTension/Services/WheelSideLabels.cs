using Knurl.SpokeTension.Core.Domain;

namespace Knurl.SpokeTension.Services;

/// <summary>
/// Presentation-only labels for a build's two sides. A wheelbuilder orients by what's attached to
/// the hub, not by which way they're facing the truing stand, so the UI never shows the raw
/// WheelSide.Left/Right names directly - those stay simple, side-agnostic storage buckets in Core
/// (SpokeBuild.Left/Right, HubGeometry's two offsets, and so on all pair up with them consistently
/// regardless of what this class calls them). This is the only place that vocabulary lives.
/// Labels are plain language ("Gear side"); the trade term ("drive") is available alongside for
/// Advanced views.
/// </summary>
public static class WheelSideLabels
{
    /// <summary>The plain-language label, or - with <paramref name="withTechnical"/> - the plain
    /// label followed by the trade term in brackets, e.g. "Gear side (drive)".</summary>
    public static string For(WheelType wheelType, WheelSide side, bool withTechnical = false)
    {
        string plain = wheelType switch
        {
            WheelType.Rear => side == WheelSide.Left ? "Non-gear side" : "Gear side",
            WheelType.FrontDisc => side == WheelSide.Left ? "Non-disc side" : "Disc side",
            WheelType.FrontRimBrake => side == WheelSide.Left ? "Side A" : "Side B",
            _ => throw new ArgumentOutOfRangeException(nameof(wheelType), wheelType, "Unknown wheel type."),
        };

        return withTechnical && Technical(wheelType, side) is string technical ? $"{plain} ({technical})" : plain;
    }

    /// <summary>The wheelbuilding trade term for a side, or null when there isn't a distinct one.</summary>
    public static string? Technical(WheelType wheelType, WheelSide side) => wheelType switch
    {
        WheelType.Rear => side == WheelSide.Left ? "non-drive" : "drive",
        WheelType.FrontDisc => side == WheelSide.Left ? "non-rotor" : "rotor",
        WheelType.FrontRimBrake => null,
        _ => throw new ArgumentOutOfRangeException(nameof(wheelType), wheelType, "Unknown wheel type."),
    };

    public static string DisplayName(WheelType wheelType) => wheelType switch
    {
        WheelType.Rear => "Rear",
        WheelType.FrontDisc => "Front, disc brakes",
        WheelType.FrontRimBrake => "Front, rim brakes",
        _ => throw new ArgumentOutOfRangeException(nameof(wheelType), wheelType, "Unknown wheel type."),
    };

    /// <summary>
    /// Which side(s) a published tension preset describes. Presets are drive-side figures (e.g.
    /// Mavic's is stated "on the free wheel side"), and the drive/rotor side - labelled Right here -
    /// is the higher-tension side of a dished wheel. A symmetric front rim-brake wheel runs both
    /// sides at the same tension, so the preset describes both.
    /// </summary>
    public static IReadOnlyList<WheelSide> PresetSides(WheelType wheelType) => wheelType switch
    {
        WheelType.Rear or WheelType.FrontDisc => [WheelSide.Right],
        WheelType.FrontRimBrake => [WheelSide.Right, WheelSide.Left],
        _ => throw new ArgumentOutOfRangeException(nameof(wheelType), wheelType, "Unknown wheel type."),
    };

    /// <summary>A note on how the two sides should compare, in plain language.</summary>
    public static string SidesNote(WheelType wheelType) => wheelType switch
    {
        WheelType.Rear => "The gear side is meant to be noticeably tighter than the other side, so each side is evened out on its own - never compared with the other.",
        WheelType.FrontDisc => "The disc side is meant to be noticeably tighter than the other side, so each side is evened out on its own - never compared with the other.",
        WheelType.FrontRimBrake => "On this wheel both sides should end up at about the same tension.",
        _ => throw new ArgumentOutOfRangeException(nameof(wheelType), wheelType, "Unknown wheel type."),
    };
}
