namespace Knurl.SpokeTension.Core.Geometry;

/// <summary>
/// The lateral-force-balance model of dish: T_left / T_right = offset_right / offset_left. A
/// standard simplified wheelbuilding model (assumes equal spoke length both sides), not a
/// first-principles structural analysis — see docs/wheel-theory.md.
/// </summary>
public static class DishCalculator
{
    /// <summary>Predicted left-to-right tension ratio, as a percentage, from flange offsets alone.</summary>
    public static double ExpectedLeftToRightRatioPercent(HubGeometry hub)
    {
        ArgumentNullException.ThrowIfNull(hub);
        if (hub.CenterToFlangeLeftMm <= 0)
            throw new ArgumentException("Centre-to-flange distance must be positive.", nameof(hub));

        return hub.CenterToFlangeRightMm / hub.CenterToFlangeLeftMm * 100.0;
    }

    /// <summary>
    /// Relative divergence between a measured left/right ratio and the geometric prediction, as a
    /// fraction of the expected ratio (e.g. 0.12 = 12% divergence).
    /// </summary>
    public static double DivergenceFraction(double measuredRatioPercent, double expectedRatioPercent)
    {
        if (expectedRatioPercent == 0) throw new ArgumentException("Expected ratio can't be zero.", nameof(expectedRatioPercent));
        return Math.Abs(measuredRatioPercent - expectedRatioPercent) / expectedRatioPercent;
    }
}
