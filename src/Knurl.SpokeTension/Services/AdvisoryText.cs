using Knurl.SpokeTension.Core.Analysis;
using Knurl.SpokeTension.Core.Domain;
using Knurl.SpokeTension.Core.Text;

namespace Knurl.SpokeTension.Services;

/// <summary>
/// Words each Core advisory for someone who has never built a wheel: plain terms, hub-relative
/// side names, and what to do about it. Core's own <see cref="Advisory.Message"/> stays the
/// technical fallback for any code this class doesn't know.
/// </summary>
public static class AdvisoryText
{
    public static string For(Advisory advisory, WheelType wheelType)
    {
        ArgumentNullException.ThrowIfNull(advisory);
        var f = advisory.Figures ?? new AdvisoryFigures();

        string sideName = advisory.Side is WheelSide side ? WheelSideLabels.For(wheelType, side) : "";
        string spoke = advisory.SpokeIndex is int index ? $"{sideName}, spoke {index}" : sideName;

        return advisory.Code switch
        {
            "max-tension-exceeded" when f is { Kgf: double kgf, ReferenceKgf: double max } =>
                $"{spoke} is at {kgf:F0} kgf - at or over your rim's limit of {max:F0} kgf. Don't tighten it any further; loosen it back under the limit.",

            "slack-spoke" when f is { Kgf: double kgf, Fraction: double fraction } =>
                $"{spoke} is very loose ({kgf:F0} kgf, less than {Percent.Of(fraction)} of the side's average). Very loose spokes break early - tighten this one first.",

            "meter-range-above" =>
                $"{spoke}: the reading is higher than your meter's chart goes for this spoke type. First check you picked the right spoke type (thinner spokes read higher). If it's right, this spoke may be too tight.",

            "meter-range-below" =>
                $"{spoke}: the reading is lower than your meter's chart goes. The spoke may be very loose, or the wrong spoke type is picked.",

            "dish-divergence" when f is { MeasuredPercent: double measured, ExpectedPercent: double expected } =>
                $"The two sides' tensions don't match what your hub's measurements predict ({WheelSideLabels.For(wheelType, WheelSide.Left)} is {measured:F0}% of {WheelSideLabels.For(wheelType, WheelSide.Right)}; about {expected:F0}% expected). The rim may not be centred over the hub - check it with a dishing tool.",

            "outside-target-window" when f is { Kgf: double mean, Window: TargetWindow window } =>
                $"{sideName}'s average ({mean:F0} kgf) is {(mean < window.MinKgf ? "below" : "above")} its target tension of {window.MinKgf:F0}-{window.MaxKgf:F0} kgf{(f.WindowBasis == TargetWindowBasis.DerivedFromDish ? " (worked out from the other side and your hub's measurements)" : "")}, so the steps move the whole side toward the middle of that range.",

            "no-target-window" =>
                f.WindowWouldBeDerived == true
                    ? $"{sideName} has no target tension yet, so it's only being evened out. Enter the hub's flange measurements under \"Hub, rim & lacing\" to work one out from the other side, or type one in."
                    : $"{sideName} has no target tension, so it's only being evened out. Type one in if you want its overall tightness checked.",

            "stddev-elevated" when f is { Fraction: double spread, GoodFraction: double good, AcceptableFraction: double acceptable } =>
                spread <= acceptable
                    ? $"{sideName} is fairly even, but not tight: its spokes typically differ from the average by about {Percent.Of(spread)}. A well-built wheel is usually within about {Percent.Of(good)}."
                    : $"{sideName} is uneven: its spokes typically differ from the average by about {Percent.Of(spread)}. A well-built wheel is usually within about {Percent.Of(good)}.",

            "partial-side" when f is { Count: int count, Total: int total } =>
                $"{sideName}: {count} of {total} spokes entered so far - the advice firms up once they're all in.",

            _ => advisory.Side is null ? advisory.Message : $"{sideName}: {advisory.Message}",
        };
    }
}
