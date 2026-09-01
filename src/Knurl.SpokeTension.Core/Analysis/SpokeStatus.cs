namespace Knurl.SpokeTension.Core.Analysis;

public enum SpokeStatus
{
    /// <summary>No reading entered for this spoke yet.</summary>
    Empty,

    /// <summary>A reading was entered but falls outside the meter's calibrated range.</summary>
    OutOfMeterRange,

    /// <summary>Converted tension is within the side's tolerance limits.</summary>
    Pass,

    /// <summary>Converted tension is outside the side's tolerance limits.</summary>
    Fail,
}
