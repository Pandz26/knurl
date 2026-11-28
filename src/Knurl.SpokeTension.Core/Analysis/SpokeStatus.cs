namespace Knurl.SpokeTension.Core.Analysis;

public enum SpokeStatus
{
    /// <summary>No reading entered for this spoke yet.</summary>
    Empty,

    /// <summary>Meter-reading mode, but no profile could be resolved to convert this reading at all.</summary>
    ProfileUnavailable,

    /// <summary>A reading was entered but falls below the selected profile's calibrated range.</summary>
    BelowMeterRange,

    /// <summary>A reading was entered but falls above the selected profile's calibrated range.</summary>
    AboveMeterRange,

    /// <summary>Converted tension is within the side's tolerance limits.</summary>
    Pass,

    /// <summary>Converted tension is outside the side's tolerance limits.</summary>
    Fail,
}
