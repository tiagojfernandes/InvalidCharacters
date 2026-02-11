namespace InvalidCharacters;

/// <summary>
/// Represents the result of validating a single content item.
/// </summary>
public sealed class ValidationResult
{
    public bool IsValid { get; set; }
    public string ContentId { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string FormatName { get; set; } = string.Empty;
    public DateTime? ContentTimestamp { get; set; }
    public List<char> InvalidCharacters { get; set; } = new();
    public string? Content { get; set; }
}
