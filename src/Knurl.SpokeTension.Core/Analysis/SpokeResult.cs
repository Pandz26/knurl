namespace Knurl.SpokeTension.Core.Analysis;

/// <summary>One spoke's outcome: its 1-based position on the wheel, its converted tension (if any), and status.</summary>
public sealed record SpokeResult(int Index, double? Kgf, SpokeStatus Status);
