namespace Knurl.SpokeTension.Core.Domain;

public enum EntryMode
{
    /// <summary>Readings are entered as unitless meter deflection and converted via a <see cref="Profiles.SpokeProfile"/>.</summary>
    MeterReading,

    /// <summary>Readings are entered directly in kgf, bypassing meter conversion entirely.</summary>
    DirectKgf,
}
