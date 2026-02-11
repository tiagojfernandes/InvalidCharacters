namespace InvalidCharacters;

/// <summary>
/// Represents a piece of content to be validated.
/// </summary>
public sealed class ContentItem
{
    public string Id { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public DateTime? Timestamp { get; set; }
}
