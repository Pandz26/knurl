namespace Knurl.SpokeTension.Core.Explanations;

/// <summary>
/// A one-or-two-sentence explanation for a stat-panel value, plus a link into
/// docs/wheel-theory.md. Content for the "explain in place" info affordance - the UI that
/// actually renders this (an on-page, touch-friendly affordance, not a hover tooltip) is a
/// front-end concern for a later step; this registry exists so that UI has real, reviewed
/// copy to bind to rather than inventing its own.
/// </summary>
public sealed record StatExplanation(string Key, string Summary, string? DocAnchor)
{
    /// <summary>Relative link to the docs file this explanation's <see cref="DocAnchor"/> lives in.</summary>
    public const string DocPath = "docs/wheel-theory.md";
}
