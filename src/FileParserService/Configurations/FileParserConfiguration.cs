namespace FileParserService.Configurations;


public class FileParserConfiguration
{
    public required string InputPath { get; set; }
    public required int Timeout { get; set; }
}
