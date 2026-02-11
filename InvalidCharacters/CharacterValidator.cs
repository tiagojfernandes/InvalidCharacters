using System.Text.RegularExpressions;

namespace InvalidCharacters;


/// Base class for character validators using regex pattern matching.
public abstract class CharacterValidator
{
    /// The name of the format ("XML", "JSON").
    public abstract string FormatName { get; }

    /// The regex pattern for invalid characters.
    protected abstract string InvalidCharactersPattern { get; }

    /// Validates content and returns the result.
    public ValidationResult Validate(ContentItem item)
    {
        var result = new ValidationResult
        {
            ContentId = item.Id,
            Source = item.Source,
            FormatName = FormatName,
            ContentTimestamp = item.Timestamp,
            IsValid = true
        };

        if (string.IsNullOrEmpty(item.Content))
            return result;

        var invalidChars = FindInvalidCharacters(item.Content);
        if (invalidChars.Count > 0)
        {
            result.IsValid = false;
            result.InvalidCharacters = invalidChars;
            result.Content = item.Content;
        }

        return result;
    }

    /// Finds all unique invalid characters in the content.
    public List<char> FindInvalidCharacters(string content)
    {
        var found = new List<char>();
        if (string.IsNullOrEmpty(content))
            return found;

        var matches = Regex.Matches(content, InvalidCharactersPattern);
        foreach (Match match in matches)
        {
            char c = match.Value[0];
            if (!found.Contains(c))
                found.Add(c);
        }
        return found;
    }
}
