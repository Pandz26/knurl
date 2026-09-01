namespace Knurl.SpokeTension.Core.Analysis;

/// <summary>
/// Both sides' independent analyses plus the left/right dish ratio, as a percentage
/// (left mean ÷ right mean × 100). Null when either side has no readings yet, or the
/// right-side mean is exactly zero.
/// </summary>
public sealed record WheelAnalysis(SideAnalysis Left, SideAnalysis Right, double? LeftToRightRatioPercent);
