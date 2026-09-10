namespace Knurl.SpokeTension.Core.Conversion;

public enum ConversionStatus
{
    Ok,

    /// <summary>The requested value is below the calibration table's minimum - refuse to extrapolate.</summary>
    BelowRange,

    /// <summary>The requested value is above the calibration table's maximum - refuse to extrapolate.</summary>
    AboveRange,
}
