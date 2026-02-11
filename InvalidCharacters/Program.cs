using InvalidCharacters;
using System.Runtime.Versioning;

/// <summary>
/// Invalid character scanner for different file formats.
/// 
/// Extensibility:
/// - Add new validators by extending CharacterValidator
/// - Add new readers by implementing IContentReader
/// - Add new writers by implementing IResultWriter
/// 
/// </summary>
[SupportedOSPlatform("windows")]
class Program
{
    static void Main(string[] args)
    {
        // Configuration
        string evtxFilePath = @"C:\temp\lab.evtx";
        string outputFilePath = @"C:\temp\validation_results.txt";
        string format = "xml";

        // Parse command line args if provided
        if (args.Length >= 1) evtxFilePath = args[0];
        if (args.Length >= 2) outputFilePath = args[1];
        if (args.Length >= 3) format = args[2].ToLowerInvariant();

        Console.WriteLine($"=== Invalid Character Scanner ({format.ToUpper()}) ===\n");

        try
        {
            // Create validator based on format
            CharacterValidator validator = format == "json"
                ? new JsonCharacterValidator()
                : new XmlCharacterValidator();

            // Create reader and writer
            IContentReader reader = new EventLogContentReader(evtxFilePath);
            using var writer = new FileResultWriter(outputFilePath);

            // Run validation
            var service = new ValidationService(validator, reader, writer);
            var summary = service.Run();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Scan complete!");
            Console.ResetColor();
            Console.WriteLine($"  Events scanned: {summary.TotalProcessed:N0}");
            Console.WriteLine($"  Invalid found:  {summary.InvalidCount:N0}");
            Console.WriteLine($"  Duration:       {summary.Duration.TotalSeconds:F2} seconds");
            Console.WriteLine($"  Results saved:  {outputFilePath}");
        }
        catch (FileNotFoundException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {ex.Message}");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {ex.Message}");
            Console.ResetColor();
        }

    }

}
