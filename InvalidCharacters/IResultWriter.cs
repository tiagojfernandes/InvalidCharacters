namespace InvalidCharacters;

/// <summary>
/// Writes validation results to a destination.
/// Implement this to add new output targets (console, file, database, etc.)
/// </summary>
public interface IResultWriter
{
    void WriteResult(ValidationResult result);
    void WriteSummary(ValidationSummary summary);
}
