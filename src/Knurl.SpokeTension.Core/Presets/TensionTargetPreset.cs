namespace Knurl.SpokeTension.Core.Presets;

/// <summary>
/// A named, suggested per-side kgf range - a starting point, never authoritative. The rim
/// manufacturer's own spec always overrides this. Ships from data (wwwroot/data/tension-targets.json),
/// and the user can add or edit presets there.
/// </summary>
public sealed record TensionTargetPreset
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }

    /// <summary>
    /// Null for a stub preset that intentionally carries no figures (e.g. carbon rims, where the
    /// safe range is set by that specific rim's layup and must come from its own manufacturer -
    /// a generalised range would be misleading). Always null together with <see cref="MaxKgf"/>.
    /// </summary>
    public double? MinKgf { get; init; }

    public double? MaxKgf { get; init; }

    /// <summary>
    /// Where this range comes from. When a figure is quoted from a manufacturer, this names them
    /// and quotes what they said, and <see cref="SourceUrl"/> links to their own documentation.
    /// When no primary manufacturer source could be found, this says so explicitly rather than
    /// citing a forum or blog as if it carried the same weight.
    /// </summary>
    public required string Source { get; init; }

    /// <summary>Link to the manufacturer's own technical documentation for this figure. Null when
    /// no primary source exists - see <see cref="Source"/> for why.</summary>
    public string? SourceUrl { get; init; }

    /// <summary>Caveat shown alongside the preset - must always convey that a rim manufacturer's
    /// own spec overrides it.</summary>
    public required string Note { get; init; }
}
