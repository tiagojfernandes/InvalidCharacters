# InvalidCharacters - Simplified Architecture

## Design Goals

| Goal | Implementation |
|------|----------------|
| **Extensibility** | Interfaces for readers/writers, abstract base for validators |
| **Performance** | Compiled regex patterns for character validation |
| **Simplicity** | Single file per concern, minimal ceremony |
| **Focused Scope** | XML and JSON formats only |

## Class Diagram

```mermaid
classDiagram
    class IContentReader {
        <<interface>>
        +string SourceName
        +ReadContent() IEnumerable~ContentItem~
    }

    class IResultWriter {
        <<interface>>
        +WriteResult(ValidationResult)
        +WriteSummary(ValidationSummary)
    }

    class CharacterValidator {
        <<abstract>>
        +string FormatName*
        #string InvalidCharactersPattern*
        +Validate(ContentItem) ValidationResult
        +FindInvalidCharacters(string) List~char~
    }

    class XmlCharacterValidator {
        +string FormatName
        #string InvalidCharactersPattern
    }

    class JsonCharacterValidator {
        +string FormatName
        #string InvalidCharactersPattern
    }

    class EventLogContentReader {
        -string _evtxFilePath
        +string SourceName
        +ReadContent() IEnumerable~ContentItem~
    }

    class FileResultWriter {
        -StreamWriter _writer
        +WriteResult(ValidationResult)
        +WriteSummary(ValidationSummary)
    }

    class ValidationService {
        -CharacterValidator _validator
        -IContentReader _reader
        -IResultWriter _writer
        -bool _onlyInvalid
        +Run() ValidationSummary
    }

    CharacterValidator <|-- XmlCharacterValidator
    CharacterValidator <|-- JsonCharacterValidator
    IContentReader <|.. EventLogContentReader
    IResultWriter <|.. FileResultWriter
    ValidationService --> CharacterValidator
    ValidationService --> IContentReader
    ValidationService --> IResultWriter
```

## Flow Diagram

```mermaid
flowchart TD
    A[Event Log .evtx] --> B[EventLogContentReader]
    B --> C[ValidationService]
    C --> D{CharacterValidator}
    D -->|XML| E[XmlCharacterValidator]
    D -->|JSON| F[JsonCharacterValidator]
    E --> G[ValidationResult]
    F --> G
    G --> H[FileResultWriter]
    H --> I[Output File .txt]
```
