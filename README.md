# InvalidCharacters

A .NET tool to detect invalid characters based on file format and RFC standards. Designed to support different input sources and validation formats — currently supporting `.evtx` file reader with XML and JSON character validation.

## Features

- Regex-based character validation following RFC standards
- Extensible architecture — easily add new readers (input sources) and validators (formats)
- Currently supports:
  - **Readers:** Windows Event Log (.evtx)
  - **Validators:** XML 1.0, JSON
- Outputs results to a text file

## Usage

```bash
dotnet run [evtxFilePath] [outputFilePath] [format]
```

**Parameters:**
- `evtxFilePath` - Path to the .evtx file (default: configured in code)
- `outputFilePath` - Path for the output results file
- `format` - `xml` or `json` (default: xml)

**Example:**
```bash
dotnet run "C:\Logs\security.evtx" "C:\Output\results.txt" xml
```

## Invalid Characters

**XML 1.0** - Characters `0x00-0x08`, `0x0B`, `0x0C`, `0x0E-0x1F`, `0x7F` are invalid (except TAB, LF, CR)

**JSON** - All control characters `0x00-0x1F` must be escaped

## Architecture

See [diagram.md](InvalidCharacters/diagram.md) for detailed architecture documentation.

## Requirements

- .NET 10.0+
- Windows (uses Windows Event Log APIs)

## License

MIT
