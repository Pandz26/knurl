using System.Globalization;

namespace Knurl.SpokeTension.Core.Text;

/// <summary>
/// Whole-number percentages for message text, written the same way on every machine. The standard
/// "P0" format follows the current culture, so the same fraction comes out as "15%", "15 %" or
/// "%15" depending on where the code runs - including the invariant culture a Linux CI runner
/// uses. Message wording shouldn't change with the machine.
/// </summary>
public static class Percent
{
    /// <summary>0.15 becomes "15%". Halves round away from zero, as "P0" does.</summary>
    public static string Of(double fraction) =>
        Math.Round(fraction * 100, MidpointRounding.AwayFromZero).ToString("0", CultureInfo.InvariantCulture) + "%";
}
