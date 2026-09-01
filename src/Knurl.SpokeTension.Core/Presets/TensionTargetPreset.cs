namespace Knurl.SpokeTension.Core.Presets;

/// <summary>
/// A named, suggested per-side kgf range — a starting point, never authoritative. The rim
/// manufacturer's own spec always overrides this. Ships from data (wwwroot/data/tension-targets.json),
/// and the user can add or edit presets there.
/// </summary>
public sealed record TensionTargetPreset
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public required double MinKgf { get; init; }
    public required double MaxKgf { get; init; }

    /// <summary>Where this range comes from, e.g. "Wheelbuilding convention (rule of thumb)".</summary>
    public required string Source { get; init; }

    /// <summary>Caveat shown alongside the preset — must always convey that a rim manufacturer's
    /// own spec overrides it.</summary>
    public required string Note { get; init; }
}
