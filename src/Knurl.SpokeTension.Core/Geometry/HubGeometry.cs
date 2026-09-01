namespace Knurl.SpokeTension.Core.Geometry;

/// <summary>
/// A hub's measurements needed to predict dish and compute spoke length. Entirely optional on a
/// build — everything upstream must keep working with this absent.
/// </summary>
public sealed record HubGeometry(
    double CenterToFlangeLeftMm,
    double CenterToFlangeRightMm,
    double FlangePcdMm,
    int SpokeHoleCount);
