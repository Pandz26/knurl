using Knurl.SpokeTension.Core.Profiles;

namespace Knurl.SpokeTension.Core.Conversion;

/// <summary>
/// Converts between a deflection-style meter reading and kgf using monotonic piecewise-linear
/// interpolation over a <see cref="SpokeProfile"/>'s calibration points. Never extrapolates: a
/// value outside the calibrated range comes back as a <see cref="ConversionStatus"/>, not a guess.
/// </summary>
public static class TensionConverter
{
    /// <summary>Meter readings are entered in steps of this size.</summary>
    public const double ReadingStep = 0.5;

    public static double RoundToReadingStep(double reading) =>
        Math.Round(reading / ReadingStep, MidpointRounding.AwayFromZero) * ReadingStep;

    public static ConversionResult ToKgf(SpokeProfile profile, double reading)
    {
        ArgumentNullException.ThrowIfNull(profile);
        var points = profile.CalibrationPoints;
        EnsureValidCalibration(points);

        double minReading = points[0].Reading;
        double maxReading = points[^1].Reading;
        if (reading < minReading) return ConversionResult.BelowRange();
        if (reading > maxReading) return ConversionResult.AboveRange();

        for (int i = 0; i < points.Count - 1; i++)
        {
            var a = points[i];
            var b = points[i + 1];
            if (reading < a.Reading || reading > b.Reading) continue;

            if (b.Reading == a.Reading) return ConversionResult.Ok(a.Kgf);
            double t = (reading - a.Reading) / (b.Reading - a.Reading);
            return ConversionResult.Ok(a.Kgf + (t * (b.Kgf - a.Kgf)));
        }

        return ConversionResult.Ok(points[^1].Kgf);
    }

    public static ConversionResult ToReading(SpokeProfile profile, double kgf)
    {
        ArgumentNullException.ThrowIfNull(profile);
        var points = profile.CalibrationPoints;
        EnsureValidCalibration(points);

        bool increasing = points[^1].Kgf >= points[0].Kgf;
        double minKgf = increasing ? points[0].Kgf : points[^1].Kgf;
        double maxKgf = increasing ? points[^1].Kgf : points[0].Kgf;
        if (kgf < minKgf) return ConversionResult.BelowRange();
        if (kgf > maxKgf) return ConversionResult.AboveRange();

        for (int i = 0; i < points.Count - 1; i++)
        {
            var a = points[i];
            var b = points[i + 1];
            bool between = increasing
                ? kgf >= a.Kgf && kgf <= b.Kgf
                : kgf <= a.Kgf && kgf >= b.Kgf;
            if (!between) continue;

            if (b.Kgf == a.Kgf) return ConversionResult.Ok(a.Reading);
            double t = (kgf - a.Kgf) / (b.Kgf - a.Kgf);
            return ConversionResult.Ok(a.Reading + (t * (b.Reading - a.Reading)));
        }

        return ConversionResult.Ok(points[^1].Reading);
    }

    /// <summary>Throws if the calibration points aren't strictly ascending in reading, or aren't
    /// monotonic (non-decreasing or non-increasing) in kgf.</summary>
    public static void EnsureValidCalibration(IReadOnlyList<CalibrationPoint> points)
    {
        if (points.Count < 2)
            throw new ArgumentException("A spoke profile needs at least two calibration points.", nameof(points));

        for (int i = 1; i < points.Count; i++)
        {
            if (points[i].Reading <= points[i - 1].Reading)
                throw new ArgumentException("Calibration points must have strictly ascending readings.", nameof(points));
        }

        bool nonDecreasing = true;
        bool nonIncreasing = true;
        for (int i = 1; i < points.Count; i++)
        {
            if (points[i].Kgf < points[i - 1].Kgf) nonDecreasing = false;
            if (points[i].Kgf > points[i - 1].Kgf) nonIncreasing = false;
        }

        if (!nonDecreasing && !nonIncreasing)
            throw new ArgumentException("Calibration points must be monotonic in kgf.", nameof(points));
    }
}
