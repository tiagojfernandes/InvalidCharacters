namespace InvalidCharacters;

/// <summary>
/// Coordinates reading, validation, and writing.
/// Uses constructor injection for extensibility.
/// </summary>
public sealed class ValidationService
{
    private readonly CharacterValidator _validator;
    private readonly IContentReader _reader;
    private readonly IResultWriter _writer;
    private readonly bool _onlyInvalid;

    public ValidationService(
        CharacterValidator validator,
        IContentReader reader,
        IResultWriter writer,
        bool onlyInvalid = true)
    {
        _validator = validator;
        _reader = reader;
        _writer = writer;
        _onlyInvalid = onlyInvalid;
    }

    public ValidationSummary Run()
    {
        var summary = new ValidationSummary
        {
            SourceName = _reader.SourceName,
            FormatName = _validator.FormatName,
            StartTime = DateTime.Now
        };

        foreach (var item in _reader.ReadContent())
        {
            summary.TotalProcessed++;

            var result = _validator.Validate(item);

            if (!result.IsValid)
            {
                summary.InvalidCount++;
                _writer.WriteResult(result);
            }
            else if (!_onlyInvalid)
            {
                _writer.WriteResult(result);
            }
        }

        summary.EndTime = DateTime.Now;
        _writer.WriteSummary(summary);

        return summary;
    }
}
