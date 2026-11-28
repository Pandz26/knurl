namespace Knurl.SpokeTension.Core.Profiles;

/// <summary>One (meter reading, kgf) calibration pair for a spoke profile.</summary>
public sealed record CalibrationPoint(double Reading, double Kgf);
