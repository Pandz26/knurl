using Knurl.SpokeTension.Core.Geometry;

namespace Knurl.SpokeTension.Core.Domain;

/// <summary>
/// A named wheel build: its spoke count, spoke type, tolerance settings, both sides' readings,
/// and optional hub/rim geometry. Every threshold here is a mutable, user-overridable default —
/// none of the advisory logic that consumes them hard-codes a threshold of its own. See
/// docs/wheel-theory.md for what each one means and why it's a convention, not a law.
/// </summary>
public sealed class SpokeBuild
{
    public const int MinSpokeCount = 16;
    public const int MaxSpokeCount = 48;
    public const int DefaultSpokeCount = 32;

    public string Name { get; set; } = "";

    private int _spokeCount = DefaultSpokeCount;
    public int SpokeCount
    {
        get => _spokeCount;
        set => _spokeCount = Math.Clamp(value, MinSpokeCount, MaxSpokeCount);
    }

    public string SpokeProfileId { get; set; } = "";
    public EntryMode EntryMode { get; set; } = EntryMode.MeterReading;

    /// <summary>Purely a labelling concern — see <see cref="WheelType"/>. Every calculation in this
    /// namespace stays agnostic to it.</summary>
    public WheelType WheelType { get; set; } = WheelType.Rear;
    public VarianceTolerance Variance { get; set; } = VarianceTolerance.Fifteen;
    public TargetWindow TargetWindow { get; set; } = TargetWindow.DefaultRearDriveSide;
    public SpokeSide Left { get; init; } = new();
    public SpokeSide Right { get; init; } = new();

    /// <summary>Optional hub measurements. The build stays fully usable without them — dish
    /// prediction and spoke length simply become unavailable.</summary>
    public HubGeometry? Hub { get; set; }

    /// <summary>Optional rim measurements. The build stays fully usable without them.</summary>
    public RimGeometry? Rim { get; set; }

    public LacingPattern Lacing { get; set; } = LacingPattern.Cross3;

    /// <summary>Relative divergence between measured and geometrically-predicted left/right ratio
    /// that triggers a dish-error warning. Default 10%, per docs/wheel-theory.md's dish section.</summary>
    public double DishDivergenceThresholdFraction { get; set; } = 0.10;

    /// <summary>Fraction of a side's mean below which a spoke is flagged as effectively slack
    /// regardless of standard deviation. Default 20%.</summary>
    public double SlackThresholdFraction { get; set; } = 0.20;

    /// <summary>Coefficient-of-variation (stddev/mean) at or below which a side is considered
    /// well-built. Default 10%, a commonly cited wheelbuilding convention.</summary>
    public double StdDevGoodThresholdFraction { get; set; } = 0.10;

    /// <summary>Coefficient-of-variation at or below which a side is considered merely acceptable.
    /// Default 20%, a commonly cited wheelbuilding convention.</summary>
    public double StdDevAcceptableThresholdFraction { get; set; } = 0.20;

    /// <summary>Nipple thread pitch, in threads per inch. Default 56 TPI, the common spoke nipple
    /// standard — configurable since not every nipple uses it.</summary>
    public double ThreadPitchTpi { get; set; } = 56.0;

    /// <summary>Real-world fraction of the ideal-elastic nipple-turn model that actually converts
    /// to tension change. Default 0.65 — a tuned convention, not a derived constant.</summary>
    public double CorrectionEfficiency { get; set; } = 0.65;
}
