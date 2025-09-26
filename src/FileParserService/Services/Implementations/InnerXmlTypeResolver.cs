using System.Xml;
using FileParserService.Models;
using FileParserService.Services.Interfaces;

namespace FileParserService.Services.Implementations;

public class InnerXmlTypeResolver : IInnerXmlTypeResolver
{
    private readonly Dictionary<string, Type> _innerXmlTypes;
    
    public InnerXmlTypeResolver()
    {
        _innerXmlTypes = new Dictionary<string, Type>
        {
            { nameof(CombinedSamplerStatus), typeof(CombinedSamplerStatus) },
            { nameof(CombinedPumpStatus), typeof(CombinedPumpStatus) },
            { nameof(CombinedOvenStatus), typeof(CombinedOvenStatus) },
        };
    }
    
    public Type ResolveInnerXmlType(string innerXml)
    {
        var document = new XmlDocument();
        document.LoadXml(innerXml);
        string rootName = document.DocumentElement.Name;
        return _innerXmlTypes[rootName];
    }
}
