namespace Knurl.SpokeTension.Core.Explanations;

/// <summary>Every stat-panel value's explanation, keyed by a stable string the UI binds to. Written
/// for someone who has never built a wheel; the trade term appears where it helps look things up.</summary>
public static class StatExplanations
{
    public static IReadOnlyDictionary<string, StatExplanation> All { get; } = new List<StatExplanation>
    {
        new(
            "mean",
            "The average tension of this side's spokes, in kgf. Don't compare it with the other side's average: on most wheels the two sides are meant to run at different tensions.",
            "#why-tension-evenness-is-judged-within-a-side-never-across-sides"),
        new(
            "stddev",
            "How much this side's spokes differ from one another (the standard deviation). Spokes within about 10% of the average is a well-built wheel; about 20% is acceptable.",
            "#why-tension-evenness-is-judged-within-a-side-never-across-sides"),
        new(
            "limits",
            "The range a spoke counts as OK in: this side's average, plus or minus your \"How even?\" setting. How even the whole side is matters more than any one spoke's badge.",
            "#why-tension-evenness-is-judged-within-a-side-never-across-sides"),
        new(
            "spoke-pass-fail",
            "Whether this spoke is within the OK range around its side's average.",
            "#why-tension-evenness-is-judged-within-a-side-never-across-sides"),
        new(
            "left-right-ratio-measured",
            "One side's average tension as a percentage of the other's (in the order named). It's the practical check of dish - how the rim is centred - from your actual readings.",
            "#dish-why-the-two-sides-run-different-tensions"),
        new(
            "left-right-ratio-expected",
            "What that percentage should be, worked out from your hub's flange measurements with a simplified model. A big gap from the measured figure usually means the rim isn't centred over the hub.",
            "#dish-why-the-two-sides-run-different-tensions"),
        new(
            "target-window",
            "A suggested tension range for this side's average: typed in, taken from a preset, or worked out from the other side's range using your hub's measurements. Each side is checked against its own range, never the other side's. Your rim maker's own figure always takes priority.",
            "#why-a-wheel-is-a-pre-tensioned-structure"),
        new(
            "spoke-length",
            "Worked out from the rim's ERD, the hub's flange size and offset, the spoke count, and the lacing pattern, using the standard formula. A starting figure - check it with a manufacturer's calculator before ordering spokes.",
            null),
        new(
            "correction-estimate",
            "A rough estimate of how far to turn this spoke's nipple to reach its side's target, from the spoke's stretch (Hooke's law) scaled down for real-world losses. Always an estimate - re-measure after turning, and after a few adjustments, since turning one spoke changes its neighbours too.",
            "#nipple-rotation-and-the-correction-estimate"),
        new(
            "max-tension-guardrail",
            "This spoke is at or over the maximum tension your rim maker states. Don't tighten it any further.",
            "#too-much-tension"),
        new(
            "slack-guardrail",
            "This spoke is far looser than the rest of its side (under about 20% of the average). Very loose spokes break early, however tight the rest of the wheel is.",
            "#too-little-tension"),
    }.ToDictionary(e => e.Key);
}
