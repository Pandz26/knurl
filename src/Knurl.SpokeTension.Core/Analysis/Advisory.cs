using Knurl.SpokeTension.Core.Domain;

namespace Knurl.SpokeTension.Core.Analysis;

/// <summary>One guardrail or observation. <see cref="Side"/>/<see cref="SpokeIndex"/> are null for
/// build-wide advisories, side-only for per-side ones, and both set for a single-spoke advisory.
/// <see cref="Message"/> is a technical, side-agnostic description; <see cref="Figures"/> carries
/// the same numbers in structured form so a UI can word it for its own audience instead.</summary>
public sealed record Advisory(
    AdvisorySeverity Severity,
    string Code,
    string Message,
    WheelSide? Side,
    int? SpokeIndex,
    AdvisoryFigures? Figures = null);

/// <summary>The numbers behind an <see cref="Advisory"/>. Which ones are set depends on its code.</summary>
public sealed record AdvisoryFigures
{
    /// <summary>The spoke's tension (single-spoke advisories) or the side's mean (side advisories).</summary>
    public double? Kgf { get; init; }

    /// <summary>What <see cref="Kgf"/> is compared against: the rim's maximum, or the side's mean.</summary>
    public double? ReferenceKgf { get; init; }

    /// <summary>The fraction that triggered the advisory: a threshold, or a measured spread.</summary>
    public double? Fraction { get; init; }

    /// <summary>A stated "good" threshold fraction, where one applies.</summary>
    public double? GoodFraction { get; init; }

    /// <summary>A stated "acceptable" threshold fraction, where one applies.</summary>
    public double? AcceptableFraction { get; init; }

    public double? MeasuredPercent { get; init; }
    public double? ExpectedPercent { get; init; }

    public int? Count { get; init; }
    public int? Total { get; init; }

    public TargetWindow? Window { get; init; }
    public TargetWindowBasis? WindowBasis { get; init; }

    /// <summary>For a missing window: true when it would be derived from the other side once hub
    /// geometry is entered, false when it simply hasn't been entered.</summary>
    public bool? WindowWouldBeDerived { get; init; }
}
