using System.Diagnostics.Eventing.Reader;
using System.Runtime.Versioning;
using System.Text;

namespace InvalidCharacters;

/// <summary>
/// Reads content from Windows Event Log (.evtx) files.
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class EventLogContentReader : IContentReader
{
    private readonly string _evtxFilePath;

    public EventLogContentReader(string evtxFilePath)
    {
        if (string.IsNullOrEmpty(evtxFilePath))
            throw new ArgumentNullException(nameof(evtxFilePath));

        if (!File.Exists(evtxFilePath))
            throw new FileNotFoundException($"Event log file not found: {evtxFilePath}");

        _evtxFilePath = evtxFilePath;
    }

    public string SourceName => $"EventLog: {Path.GetFileName(_evtxFilePath)}";

    public IEnumerable<ContentItem> ReadContent()
    {
        var query = new EventLogQuery(_evtxFilePath, PathType.FilePath);
        using var reader = new EventLogReader(query);

        EventRecord? record;
        while ((record = reader.ReadEvent()) != null)
        {
            using (record)
            {
                yield return new ContentItem
                {
                    Id = record.RecordId?.ToString() ?? record.Id.ToString(),
                    Content = ExtractEventData(record),
                    Source = _evtxFilePath,
                    Timestamp = record.TimeCreated
                };
            }
        }
    }

    private static string ExtractEventData(EventRecord record)
    {
        if (record.Properties == null || record.Properties.Count == 0)
            return string.Empty;

        var sb = new StringBuilder();
        for (int i = 0; i < record.Properties.Count; i++)
        {
            if (i > 0) sb.Append("; ");
            var value = record.Properties[i].Value;
            if (value != null)
                sb.Append(value.ToString());
        }
        return sb.ToString();
    }
}
