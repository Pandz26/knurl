using Knurl.SpokeTension.Core.Geometry;

namespace Knurl.SpokeTension.Core.Domain;

/// <summary>
/// A named wheel build: its spoke count, spoke type, tolerance settings, both sides' readings,
/// and optional hub/rim geometry. Every threshold here is a mutable, user-overridable default -
/// none of the advisory logic that consumes them hard-codes a threshold of its own. See
/// docs/wheel-theory.md for what each one means and why it's a convention, not a law.
/// </summary>
public sealed class SpokeBuild
{
    public const int MinSpokeCount = 16;
    public const int MaxSpokeCount = 48;
    public const int DefaultSpokeCount = 32;

    public string Name { get; set; } = "";

    /// <summary>
    /// Whether target windows are checked (<see cref="BuildMode.Advanced"/>) or each side is only
    /// balanced around its own average (<see cref="BuildMode.Simple"/>). Defaults to Advanced so a
    /// build that predates this setting - or any caller that doesn't set it - keeps the full
    /// checks it always had; the app starts each new build in Simple explicitly.
    /// </summary>
    public BuildMode Mode { get; set; } = BuildMode.Advanced;

    private int _spokeCount = DefaultSpokeCount;

    /// <summary>
    /// The wheel's total spoke count - as stamped on the hub or counted at the rim, not the count
    /// on one side - split evenly across <see cref="Left"/> and <see cref="Right"/>. Always even:
    /// an odd input rounds up to the next even number after clamping to
    /// [<see cref="MinSpokeCount"/>, <see cref="MaxSpokeCount"/>], which stays in range only
    /// because both of those bounds are themselves even.
    /// </summary>
    public int SpokeCount
    {
        get => _spokeCount;
        set
        {
            int clamped = Math.Clamp(value, MinSpokeCount, MaxSpokeCount);
            _spokeCount = clamped % 2 == 0 ? clamped : clamped + 1;
        }
    }

    /// <summary>Spokes on one side - always exactly half of <see cref="SpokeCount"/>.</summary>
    public int SpokeCountPerSide => SpokeCount / 2;

    public string SpokeProfileId { get; set; } = "";
    public EntryMode EntryMode { get; set; } = EntryMode.MeterReading;

    /// <summary>Purely a labelling concern - see <see cref="WheelType"/>. Every calculation in this
    /// namespace stays agnostic to it.</summary>
    public WheelType WheelType { get; set; } = WheelType.Rear;
    public VarianceTolerance Variance { get; set; } = VarianceTolerance.Fifteen;
    /// <summary>Target window entered for the left side. Null means none entered. Ignored while
    /// <see cref="DerivedTargetWindowSide"/> is Left - see <see cref="Analysis.TargetWindowResolver"/>.</summary>
    public TargetWindow? LeftTargetWindow { get; set; }

    /// <summary>Target window entered for the right side. Defaults to a common drive-side range,
    /// matching the default <see cref="WheelType.Rear"/> build, where the UI labels the right side
    /// as the drive side.</summary>
    public TargetWindow? RightTargetWindow { get; set; } = TargetWindow.DefaultRearDriveSide;

    /// <summary>
    /// The side (if any) whose target window is derived from the other side's entered window via
    /// the hub's predicted dish ratio, instead of being entered. Defaults to Left (the non-drive
    /// side under the default rear-wheel labelling), because published targets are drive-side
    /// figures and the non-drive side is meant to sit lower. Null means both sides are entered
    /// independently.
    /// </summary>
    public WheelSide? DerivedTargetWindowSide { get; set; } = WheelSide.Left;

    public TargetWindow? GetEnteredTargetWindow(WheelSide side) =>
        side == WheelSide.Left ? LeftTargetWindow : RightTargetWindow;

    public void SetEnteredTargetWindow(WheelSide side, TargetWindow? window)
    {
        if (side == WheelSide.Left) LeftTargetWindow = window;
        else RightTargetWindow = window;
    }

    public SpokeSide Left { get; init; } = new();
    public SpokeSide Right { get; init; } = new();

    /// <summary>Optional hub measurements. The build stays fully usable without them - dish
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
    /// standard - configurable since not every nipple uses it.</summary>
    public double ThreadPitchTpi { get; set; } = 56.0;

    /// <summary>Real-world fraction of the ideal-elastic nipple-turn model that actually converts
    /// to tension change. Default 0.65 - a tuned convention, not a derived constant.</summary>
    public double CorrectionEfficiency { get; set; } = 0.65;

    /// <summary>The most a builder is told to turn any one nipple before re-measuring, in turns,
    /// when no turn estimate is available. Default ¼ turn, following Park Tool's truing guidance
    /// (a quarter turn at a time) - a working practice, not a physical limit.</summary>
    public double SuggestedTurnStep { get; set; } = 0.25;
}
