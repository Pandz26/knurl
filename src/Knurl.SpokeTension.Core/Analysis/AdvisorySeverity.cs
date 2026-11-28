namespace Knurl.SpokeTension.Core.Analysis;

/// <summary>Ordered loosely by urgency: Danger demands action, Warning deserves attention, Info is
/// context. Never collapse these into one generic "out of tolerance" message.</summary>
public enum AdvisorySeverity
{
    Info,
    Warning,
    Danger,
}
