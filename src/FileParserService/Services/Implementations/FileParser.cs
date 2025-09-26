using System.Xml.Serialization;
using FileParserService.Models;
using FileParserService.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace FileParserService.Services.Implementations;

public class FileParser : IFileParser
{
    private readonly ILogger<FileParser> _logger;
    private readonly IInnerXmlTypeResolver _innerXmlTypeResolver;
    private readonly XmlSerializer _xmlSerializer;

    public FileParser(ILogger<FileParser> logger, IInnerXmlTypeResolver innerXmlTypeResolver)
    {
        _logger = logger;
        _innerXmlTypeResolver = innerXmlTypeResolver;
        _xmlSerializer = new XmlSerializer(typeof(InstrumentStatus));
    }
    
    public async Task<InstrumentStatus> ParseXmlFile(string filePath)
    {
        try
        {
            using (FileStream fileStream = new FileStream(filePath, FileMode.OpenOrCreate))
            {
                var result = _xmlSerializer.Deserialize(fileStream) as InstrumentStatus;
                foreach (var deviceStatus in result.DeviceStatuses)
                {
                    var innerXmlType = _innerXmlTypeResolver.ResolveInnerXmlType(deviceStatus.RapidControlStatus);
                    var innerSerializer = new XmlSerializer(innerXmlType);
                    var stringReader = new StringReader(deviceStatus.RapidControlStatus);
                    deviceStatus.CombinedDeviceStatus = innerSerializer.Deserialize(stringReader) as CombinedDeviceStatus ?? throw new NullReferenceException();
                }
                return result;
            }
        }
        catch
        {
        }
        return null;
    }
}
