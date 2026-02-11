namespace InvalidCharacters;

/// <summary>
/// Reads content from a source for validation.
/// Implement this to add new content sources (files, databases, APIs, etc.)
/// </summary>
public interface IContentReader
{
    string SourceName { get; }
    IEnumerable<ContentItem> ReadContent();
}
