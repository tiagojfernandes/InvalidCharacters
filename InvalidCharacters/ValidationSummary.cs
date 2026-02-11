namespace InvalidCharacters;

/// <summary>
/// Summary statistics from a validation run.
/// </summary>
public sealed class ValidationSummary
{
    public string SourceName { get; set; } = string.Empty;
    public string FormatName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int TotalProcessed { get; set; }
    public int InvalidCount { get; set; }

    public TimeSpan Duration => EndTime - StartTime;
    public int ValidCount => TotalProcessed - InvalidCount;
}
