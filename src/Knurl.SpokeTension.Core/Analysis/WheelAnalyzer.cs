using Knurl.SpokeTension.Core.Conversion;
using Knurl.SpokeTension.Core.Domain;
using Knurl.SpokeTension.Core.Profiles;

namespace Knurl.SpokeTension.Core.Analysis;

/// <summary>Computes independent per-side statistics and the cross-side dish ratio for a build.</summary>
public static class WheelAnalyzer
{
    /// <summary>
    /// <paramref name="profile"/> is required for <see cref="EntryMode.MeterReading"/> builds; pass
    /// <c>null</c> for <see cref="EntryMode.DirectKgf"/> builds, or when the selected profile can't
    /// be resolved (every meter-mode spoke is then reported as <see cref="SpokeStatus.ProfileUnavailable"/>).
    /// </summary>
    public static WheelAnalysis Analyze(SpokeBuild build, SpokeProfile? profile)
    {
        ArgumentNullException.ThrowIfNull(build);

        var left = AnalyzeSide(WheelSide.Left, build.Left, build, profile);
        var right = AnalyzeSide(WheelSide.Right, build.Right, build, profile);

        double? ratio = left.SampleCount > 0 && right.SampleCount > 0 && right.MeanKgf != 0
            ? left.MeanKgf / right.MeanKgf * 100.0
            : null;

        return new WheelAnalysis(left, right, ratio);
    }

    private static SideAnalysis AnalyzeSide(WheelSide side, SpokeSide spokeSide, SpokeBuild build, SpokeProfile? profile)
    {
        int spokeCount = build.SpokeCountPerSide;
        var kgfPerSpoke = new double?[spokeCount];
        var emptyStatusPerSpoke = new SpokeStatus[spokeCount];

        for (int i = 0; i < spokeCount; i++)
        {
            double? raw = i < spokeSide.Readings.Count ? spokeSide.Readings[i] : null;
            if (raw is null)
            {
                emptyStatusPerSpoke[i] = SpokeStatus.Empty;
                continue;
            }

            if (build.EntryMode == EntryMode.DirectKgf)
            {
                kgfPerSpoke[i] = raw.Value;
                continue;
            }

            if (profile is null)
            {
                emptyStatusPerSpoke[i] = SpokeStatus.ProfileUnavailable;
                continue;
            }

            var conversion = TensionConverter.ToKgf(profile, raw.Value);
            if (conversion.IsOk)
            {
                kgfPerSpoke[i] = conversion.Value;
            }
            else
            {
                emptyStatusPerSpoke[i] = conversion.Status == ConversionStatus.BelowRange
                    ? SpokeStatus.BelowMeterRange
                    : SpokeStatus.AboveMeterRange;
            }
        }

        var values = new List<double>(spokeCount);
        foreach (var v in kgfPerSpoke)
        {
            if (v is double d) values.Add(d);
        }

        double mean = values.Count > 0 ? values.Average() : 0.0;
        double stdDev = SampleStandardDeviation(values, mean);

        double fraction = build.Variance.ToFraction();
        double upperLimit = mean * (1 + fraction);
        double lowerLimit = mean * (1 - fraction);

        ConversionResult? upperReading = profile is not null ? TensionConverter.ToReading(profile, upperLimit) : null;
        ConversionResult? lowerReading = profile is not null ? TensionConverter.ToReading(profile, lowerLimit) : null;

        var spokes = new List<SpokeResult>(spokeCount);
        for (int i = 0; i < spokeCount; i++)
        {
            if (kgfPerSpoke[i] is double kgf)
            {
                var status = kgf >= lowerLimit && kgf <= upperLimit ? SpokeStatus.Pass : SpokeStatus.Fail;
                spokes.Add(new SpokeResult(i + 1, kgf, status));
            }
            else
            {
                spokes.Add(new SpokeResult(i + 1, null, emptyStatusPerSpoke[i]));
            }
        }

        var targetWindow = TargetWindowResolver.Resolve(build, side);
        bool outsideTarget = values.Count > 0 && targetWindow is not null && !targetWindow.Window.Contains(mean);

        return new SideAnalysis(
            side,
            values.Count,
            mean,
            stdDev,
            upperLimit,
            lowerLimit,
            upperReading,
            lowerReading,
            targetWindow,
            outsideTarget,
            spokes);
    }

    private static double SampleStandardDeviation(IReadOnlyList<double> values, double mean)
    {
        if (values.Count < 2) return 0.0;

        double sumSquares = 0;
        foreach (var v in values)
        {
            double d = v - mean;
            sumSquares += d * d;
        }

        return Math.Sqrt(sumSquares / (values.Count - 1));
    }
}
