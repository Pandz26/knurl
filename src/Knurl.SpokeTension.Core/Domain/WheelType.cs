namespace Knurl.SpokeTension.Core.Domain;

/// <summary>
/// How a build's two hub flanges relate to each other physically. Purely a labelling concern -
/// WheelAnalyzer, WheelAdvisor, DishCalculator, SpokeLengthCalculator, and CorrectionAdvisor all
/// stay entirely agnostic to it and operate on <see cref="WheelSide"/>.Left/Right regardless of
/// which type is selected. See Knurl.SpokeTension.Services.WheelSideLabels for how a wheel type
/// maps to what the UI actually calls each side.
/// </summary>
public enum WheelType
{
    Rear,
    FrontDisc,
    FrontRimBrake,
}
