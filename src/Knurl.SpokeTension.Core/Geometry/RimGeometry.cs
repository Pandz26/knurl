namespace Knurl.SpokeTension.Core.Geometry;

/// <summary>
/// A rim's measurements needed to compute spoke length and apply a hard tension ceiling.
/// <see cref="MaxSpokeTensionKgf"/> is a user input with no default — it is never guessed, and
/// when set, no calculated or advised value may exceed it.
/// </summary>
public sealed record RimGeometry(double ErdMm, double? MaxSpokeTensionKgf);
