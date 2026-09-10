namespace Knurl.SpokeTension.Core.Explanations;

/// <summary>Every stat-panel value's explanation, keyed by a stable string the UI binds to.</summary>
public static class StatExplanations
{
    public static IReadOnlyDictionary<string, StatExplanation> All { get; } = new List<StatExplanation>
    {
        new(
            "mean",
            "The average tension across this side's entered spokes, in kgf. Never compare it directly to the other side's mean — dish means the two sides are supposed to run at different tensions.",
            "#why-tension-evenness-is-judged-within-a-side-never-across-sides"),
        new(
            "stddev",
            "How consistent tension is across this side's spokes. Roughly ±10% of the mean is considered a well-built wheel; ±20% is merely acceptable.",
            "#why-tension-evenness-is-judged-within-a-side-never-across-sides"),
        new(
            "limits",
            "The pass/fail band for this side: mean × (1 ± the selected variance). A tight standard deviation across the whole side matters more than any single spoke's pass/fail badge.",
            "#why-tension-evenness-is-judged-within-a-side-never-across-sides"),
        new(
            "spoke-pass-fail",
            "Whether this spoke's tension falls inside the side's ± variance band around the mean.",
            "#why-tension-evenness-is-judged-within-a-side-never-across-sides"),
        new(
            "left-right-ratio-measured",
            "One side's mean tension divided by the other's (in the order named above), as a percentage — the practical dish check from your actual readings.",
            "#dish-why-the-two-sides-run-different-tensions"),
        new(
            "left-right-ratio-expected",
            "The dish ratio your hub's flange offsets predict, from a simplified force-balance model, in the same order named above. Compare it to the measured ratio — a large gap usually means the hub isn't centred between the dropouts.",
            "#dish-why-the-two-sides-run-different-tensions"),
        new(
            "target-window",
            "A suggested kgf range for this side's mean, from a named preset or your own numbers. Never authoritative — your rim manufacturer's own spec always overrides it.",
            "#why-a-wheel-is-a-pre-tensioned-structure"),
        new(
            "spoke-length",
            "Computed from ERD, flange PCD, offset, spoke count, and cross pattern using the standard spoke-length formula. A starting figure — check it against a manufacturer's calculator before ordering spokes.",
            null),
        new(
            "correction-estimate",
            "An estimated nipple-turn correction to bring this spoke to its side's resolved target — that side's own mean when the mean is within the target window, otherwise the window's midpoint — from Hooke's law scaled by a real-world efficiency factor. Always an estimate — recheck with your tension meter after turning, and re-measure after a few adjustments rather than working straight down the list, since turning one spoke changes tension on its neighbours.",
            "#nipple-rotation-and-the-correction-estimate"),
        new(
            "max-tension-guardrail",
            "This spoke has reached or passed the rim manufacturer's stated maximum tension. Stop tightening it.",
            "#too-much-tension"),
        new(
            "slack-guardrail",
            "This spoke has dropped below roughly 20% of its side's mean — effectively slack, and a fatigue risk regardless of how tight the rest of the wheel is.",
            "#too-little-tension"),
    }.ToDictionary(e => e.Key);
}
