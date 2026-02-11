using System.Text;

namespace InvalidCharacters;

/// <summary>
/// Writes validation results to a file.
/// </summary>
public sealed class FileResultWriter : IResultWriter, IDisposable
{
    private readonly StreamWriter _writer;

    public FileResultWriter(string outputPath)
    {
        _writer = new StreamWriter(outputPath, false, Encoding.UTF8);
    }

    public void WriteResult(ValidationResult result)
    {
        _writer.WriteLine($"Record: {result.ContentId}");
        _writer.WriteLine($"Time: {result.ContentTimestamp:yyyy-MM-dd HH:mm:ss}");
        _writer.Write("Invalid Characters: ");
        for (int i = 0; i < result.InvalidCharacters.Count; i++)
        {
            if (i > 0) _writer.Write(", ");
            _writer.Write($"0x{(int)result.InvalidCharacters[i]:X2}");
        }
        _writer.WriteLine();

        if (result.Content != null)
        {
            const int maxLen = 500;
            var content = result.Content.Length > maxLen
                ? result.Content.Substring(0, maxLen) + "..."
                : result.Content;
            _writer.WriteLine($"Content: {content}");
        }
        _writer.WriteLine();
    }

    public void WriteSummary(ValidationSummary summary)
    {
        _writer.WriteLine(new string('-', 60));
        _writer.WriteLine("SUMMARY");
        _writer.WriteLine($"Source: {summary.SourceName}");
        _writer.WriteLine($"Format: {summary.FormatName}");
        _writer.WriteLine($"Total processed: {summary.TotalProcessed:N0}");
        _writer.WriteLine($"Valid: {summary.ValidCount:N0}");
        _writer.WriteLine($"Invalid: {summary.InvalidCount:N0}");
        _writer.WriteLine($"Duration: {summary.Duration.TotalSeconds:F2} seconds");
    }

    public void Dispose() => _writer.Dispose();
}
