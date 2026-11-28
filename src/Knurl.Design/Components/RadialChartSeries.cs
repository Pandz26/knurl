namespace Knurl.Design.Components;

/// <summary>One point on a <see cref="RadialChart"/> series. Null <see cref="Value"/> means no
/// data at that position - the chart skips it rather than plotting a fabricated zero.</summary>
public readonly record struct RadialChartPoint(double? Value, bool OutOfRange);

/// <summary>
/// One closed-polygon series on a <see cref="RadialChart"/>: a value (or absence of one) at every
/// position, plus the mean and tolerance band drawn for that series specifically. Never pool
/// multiple series' points into a single one - each series is independent by design.
/// </summary>
public sealed record RadialChartSeries(
    string Label,
    string ColorVar,
    IReadOnlyList<RadialChartPoint> Points,
    double? Mean,
    double? LowerLimit,
    double? UpperLimit);
