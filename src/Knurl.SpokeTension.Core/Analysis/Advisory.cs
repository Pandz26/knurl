using Knurl.SpokeTension.Core.Domain;

namespace Knurl.SpokeTension.Core.Analysis;

/// <summary>One guardrail or observation. <see cref="Side"/>/<see cref="SpokeIndex"/> are null for
/// build-wide advisories, side-only for per-side ones, and both set for a single-spoke advisory.</summary>
public sealed record Advisory(
    AdvisorySeverity Severity,
    string Code,
    string Message,
    WheelSide? Side,
    int? SpokeIndex);
