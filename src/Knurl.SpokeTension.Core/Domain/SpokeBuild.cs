namespace Knurl.SpokeTension.Core.Domain;

/// <summary>A named wheel build: its spoke count, spoke type, tolerance settings, and both sides' readings.</summary>
public sealed class SpokeBuild
{
    public const int MinSpokeCount = 16;
    public const int MaxSpokeCount = 48;
    public const int DefaultSpokeCount = 32;

    public string Name { get; set; } = "";

    private int _spokeCount = DefaultSpokeCount;
    public int SpokeCount
    {
        get => _spokeCount;
        set => _spokeCount = Math.Clamp(value, MinSpokeCount, MaxSpokeCount);
    }

    public string SpokeProfileId { get; set; } = "";
    public EntryMode EntryMode { get; set; } = EntryMode.MeterReading;
    public VarianceTolerance Variance { get; set; } = VarianceTolerance.Fifteen;
    public TargetWindow TargetWindow { get; set; } = TargetWindow.DefaultRearDriveSide;
    public SpokeSide Left { get; init; } = new();
    public SpokeSide Right { get; init; } = new();
}
