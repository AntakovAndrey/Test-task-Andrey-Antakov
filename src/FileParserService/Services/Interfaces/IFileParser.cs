using SharedModels.Models;

namespace FileParserService.Services.Interfaces;

public interface IFileParser
{
    public InstrumentStatus ParseXmlFile(string filePath);
}
