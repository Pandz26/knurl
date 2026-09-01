namespace Knurl.SpokeTension.Core.Profiles;

/// <summary>
/// A spoke type's deflection-meter calibration curve. <see cref="CalibrationPoints"/> must be
/// ordered by ascending <see cref="CalibrationPoint.Reading"/> and monotonic in
/// <see cref="CalibrationPoint.Kgf"/> (either direction) — see <see cref="TensionConverter"/>.
/// </summary>
public sealed record SpokeProfile
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public required string Description { get; init; }

    /// <summary>True when the calibration points are placeholders, not the meter manufacturer's chart.</summary>
    public bool Unverified { get; init; }

    /// <summary>Free-text note, e.g. instructing the user to replace placeholder points with their meter's chart.</summary>
    public string? Comment { get; init; }

    public required IReadOnlyList<CalibrationPoint> CalibrationPoints { get; init; }
}
