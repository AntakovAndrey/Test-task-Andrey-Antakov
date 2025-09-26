using FileParserService.Models;

namespace FileParserService.Services.Interfaces;

public interface IFileParser
{
    public Task<InstrumentStatus> ParseXmlFile(string filePath);
}
