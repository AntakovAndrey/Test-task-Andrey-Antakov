using System.Xml.Serialization;
using FileParserService.Enums;
using FileParserService.Services.Interfaces;
using Microsoft.Extensions.Logging;
using SharedModels.Models;

namespace FileParserService.Services.Implementations;

public class FileParser : IFileParser
{
    private readonly ILogger<FileParser> _logger;
    private readonly IInnerXmlTypeResolver _innerXmlTypeResolver;
    private readonly XmlSerializer _xmlSerializer;
    private readonly List<string> _moduleStates;

    public FileParser(ILogger<FileParser> logger, IInnerXmlTypeResolver innerXmlTypeResolver)
    {
        _logger = logger;
        _innerXmlTypeResolver = innerXmlTypeResolver;
        _xmlSerializer = new XmlSerializer(typeof(InstrumentStatus));
        _moduleStates = new List<string>
        {
            "Online",
            "Run",
            "NotReady",
            "Offline",
        };
    }
    
    public InstrumentStatus ParseXmlFile(string filePath)
    {
        using (FileStream fileStream = new FileStream(filePath, FileMode.OpenOrCreate))
        {
            var result = _xmlSerializer.Deserialize(fileStream) as InstrumentStatus;
            if (result == null)
            {
                throw new FileNotFoundException("The file could not be found or is invalid.");
            }
            foreach (var deviceStatus in result.DeviceStatuses)
            {
                var random = new Random();
                var innerXmlType = _innerXmlTypeResolver.ResolveInnerXmlType(deviceStatus.RapidControlStatus);
                var innerSerializer = new XmlSerializer(innerXmlType);
                var stringReader = new StringReader(deviceStatus.RapidControlStatus);
                deviceStatus.CombinedDeviceStatus = innerSerializer.Deserialize(stringReader) as CombinedDeviceStatus ?? throw new NullReferenceException();
                deviceStatus.CombinedDeviceStatus.ModuleState = _moduleStates[random.Next(_moduleStates.Count)];
            }
            return result;
        }
    }
}
