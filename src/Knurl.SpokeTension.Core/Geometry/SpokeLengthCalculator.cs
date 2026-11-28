using Knurl.SpokeTension.Core.Domain;

namespace Knurl.SpokeTension.Core.Geometry;

/// <summary>
/// The standard spoke-length formula: two circles (rim hole circle, hub flange circle) separated
/// by an axial offset, connected by a chord whose angular offset comes from the lacing cross
/// number. This is a build aid - a starting figure to check against a manufacturer's calculator,
/// not a substitute for one. It deliberately omits the small (~1mm) nipple-seat correction some
/// calculators subtract, since that correction is rim/nipple-specific and not one of this tool's
/// inputs - treat the result as very slightly long, not exact to the millimetre.
/// </summary>
public static class SpokeLengthCalculator
{
    /// <summary>
    /// Computes spoke length in mm from effective rim diameter, flange pitch-circle diameter,
    /// the flange's axial offset from the rim centreline, total spoke count, and lacing pattern.
    /// </summary>
    public static double ComputeMm(double erdMm, double pcdMm, double offsetMm, int spokeCount, LacingPattern lacing)
    {
        if (spokeCount <= 0) throw new ArgumentOutOfRangeException(nameof(spokeCount), spokeCount, "Spoke count must be positive.");

        double rimRadius = erdMm / 2.0;
        double hubRadius = pcdMm / 2.0;
        int crosses = lacing.CrossNumber();

        // Angle between a spoke's hub hole and its rim hole, in radians.
        double angleRad = 4.0 * Math.PI * crosses / spokeCount;

        double lengthSquared = (rimRadius * rimRadius)
            + (hubRadius * hubRadius)
            - (2 * rimRadius * hubRadius * Math.Cos(angleRad))
            + (offsetMm * offsetMm);

        return Math.Sqrt(lengthSquared);
    }

    /// <summary>Computes spoke length for one side of a build, or null if hub/rim geometry isn't set.</summary>
    public static double? ComputeForSide(SpokeBuild build, WheelSide side)
    {
        ArgumentNullException.ThrowIfNull(build);

        if (build.Hub is not { } hub || build.Rim is not { } rim) return null;

        double offset = side == WheelSide.Left ? hub.CenterToFlangeLeftMm : hub.CenterToFlangeRightMm;
        return ComputeMm(rim.ErdMm, hub.FlangePcdMm, offset, build.SpokeCount, build.Lacing);
    }
}
