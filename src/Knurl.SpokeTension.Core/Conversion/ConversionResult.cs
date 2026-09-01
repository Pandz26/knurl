namespace Knurl.SpokeTension.Core.Conversion;

/// <summary>The result of a table-driven conversion: either a value, or a clear out-of-range status.</summary>
public readonly record struct ConversionResult
{
    public double Value { get; }
    public ConversionStatus Status { get; }

    public bool IsOk => Status == ConversionStatus.Ok;

    private ConversionResult(double value, ConversionStatus status)
    {
        Value = value;
        Status = status;
    }

    public static ConversionResult Ok(double value) => new(value, ConversionStatus.Ok);

    public static ConversionResult BelowRange() => new(0, ConversionStatus.BelowRange);

    public static ConversionResult AboveRange() => new(0, ConversionStatus.AboveRange);
}
