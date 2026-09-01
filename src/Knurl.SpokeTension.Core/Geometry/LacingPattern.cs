namespace Knurl.SpokeTension.Core.Geometry;

public enum LacingPattern
{
    Radial,
    Cross1,
    Cross2,
    Cross3,
}

public static class LacingPatternExtensions
{
    /// <summary>How many times a spoke crosses others on its way from flange to rim.</summary>
    public static int CrossNumber(this LacingPattern lacing) => lacing switch
    {
        LacingPattern.Radial => 0,
        LacingPattern.Cross1 => 1,
        LacingPattern.Cross2 => 2,
        LacingPattern.Cross3 => 3,
        _ => throw new ArgumentOutOfRangeException(nameof(lacing), lacing, "Unknown lacing pattern."),
    };
}
