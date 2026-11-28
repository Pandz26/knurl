namespace Knurl.SpokeTension.Core.Domain;

/// <summary>
/// One side's raw spoke readings. <c>null</c> means the spoke hasn't been entered yet; the list
/// may be shorter or longer than the build's spoke count without issue - <see cref="WheelAnalyzer"/>
/// treats any missing index as not-yet-entered.
/// </summary>
public sealed class SpokeSide
{
    public List<double?> Readings { get; init; } = [];
}
