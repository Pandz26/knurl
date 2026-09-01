namespace Knurl.SpokeTension.Core.Correction;

/// <summary>Rounds a raw turn count to the nearest eighth-turn and renders it as a mechanic reads
/// a spoke wrench — "tighten ¼ turn (estimate)" — never as a raw decimal.</summary>
public static class TurnFormatter
{
    private static readonly string[] EighthGlyphs = ["", "⅛", "¼", "⅜", "½", "⅝", "¾", "⅞"];

    public static double RoundToNearestEighth(double turns) =>
        Math.Round(turns * 8.0, MidpointRounding.AwayFromZero) / 8.0;

    /// <summary>Formats a raw (unrounded) signed turn count. Positive tightens, negative loosens.</summary>
    public static (double RoundedTurns, CorrectionDirection Direction, string Display) Format(double rawTurns)
    {
        double rounded = RoundToNearestEighth(rawTurns);

        if (rounded == 0)
            return (0, CorrectionDirection.None, "at target — no adjustment needed");

        var direction = rounded > 0 ? CorrectionDirection.Tighten : CorrectionDirection.Loosen;
        string verb = direction == CorrectionDirection.Tighten ? "tighten" : "loosen";

        double magnitude = Math.Abs(rounded);
        int whole = (int)magnitude;
        int eighths = (int)Math.Round((magnitude - whole) * 8.0, MidpointRounding.AwayFromZero);
        if (eighths == 8) { whole += 1; eighths = 0; }

        string fractionPart = whole == 0
            ? EighthGlyphs[eighths]
            : eighths == 0 ? whole.ToString() : $"{whole}{EighthGlyphs[eighths]}";

        string turnWord = magnitude > 1 ? "turns" : "turn";
        return (rounded, direction, $"{verb} {fractionPart} {turnWord} (estimate)");
    }
}
