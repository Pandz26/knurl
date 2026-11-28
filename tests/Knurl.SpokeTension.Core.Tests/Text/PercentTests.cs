using System.Globalization;
using Knurl.SpokeTension.Core.Text;

namespace Knurl.SpokeTension.Core.Tests.Text;

public class PercentTests
{
    [Theory]
    [InlineData("")]        // invariant - what a Linux CI runner uses
    [InlineData("en-GB")]
    [InlineData("fr-FR")]   // "15 %" with P0
    [InlineData("tr-TR")]   // "%15" with P0
    public void Of_IsTheSameInEveryCulture(string cultureName)
    {
        CultureInfo culture;
        try
        {
            culture = CultureInfo.GetCultureInfo(cultureName);
        }
        catch (CultureNotFoundException)
        {
            return; // a globalization-invariant runtime only has the invariant culture to offer
        }

        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = culture;

            Assert.Equal("15%", Percent.Of(0.15));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Theory]
    [InlineData(0.0, "0%")]
    [InlineData(0.105, "11%")] // half rounds away from zero
    [InlineData(0.2, "20%")]
    [InlineData(1.0, "100%")]
    public void Of_RoundsToAWholeNumber(double fraction, string expected)
    {
        Assert.Equal(expected, Percent.Of(fraction));
    }
}
