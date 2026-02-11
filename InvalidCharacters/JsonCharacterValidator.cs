namespace InvalidCharacters;

/// <summary>
/// Validates content for characters that must be escaped in JSON.
/// Invalid/must escape: 0x00-0x1F (all control characters)
/// </summary>
public sealed class JsonCharacterValidator : CharacterValidator
{
    public override string FormatName => "JSON";

    // Regex pattern for all control characters
    protected override string InvalidCharactersPattern => @"[\x00-\x1F]";
}
