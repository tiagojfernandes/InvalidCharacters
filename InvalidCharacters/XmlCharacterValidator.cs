namespace InvalidCharacters;

/// <summary>
/// Validates content for characters invalid in XML 1.0.
/// Invalid: 0x00-0x08, 0x0B, 0x0C, 0x0E-0x1F, 0x7F
/// Allowed: TAB (0x09), LF (0x0A), CR (0x0D)
/// </summary>
public sealed class XmlCharacterValidator : CharacterValidator
{
    public override string FormatName => "XML";

    // Regex pattern for control characters excluding tab, newline, and carriage return
    // https://www.rfc-editor.org/rfc/rfc3470
    protected override string InvalidCharactersPattern => @"[\x00-\x08\x0B\x0C\x0E-\x1F\x7F]";
}
