using Knurl.SpokeTension.Core.Conversion;
using Knurl.SpokeTension.Core.Domain;

namespace Knurl.SpokeTension.Core.Analysis;

/// <summary>
/// One side's full analysis. <see cref="MeanKgf"/> and <see cref="StdDevKgf"/> are 0 when
/// <see cref="SampleCount"/> is 0 (nothing entered) or, for <see cref="StdDevKgf"/>, when
/// <see cref="SampleCount"/> is 1 (sample standard deviation is undefined for n &lt; 2) -
/// callers should check <see cref="SampleCount"/> before treating them as meaningful.
/// </summary>
public sealed record SideAnalysis(
    WheelSide Side,
    int SampleCount,
    double MeanKgf,
    double StdDevKgf,
    double UpperLimitKgf,
    double LowerLimitKgf,
    ConversionResult? UpperLimitReading,
    ConversionResult? LowerLimitReading,
    ResolvedTargetWindow? TargetWindow,
    bool IsMeanOutsideTargetWindow,
    IReadOnlyList<SpokeResult> Spokes);
