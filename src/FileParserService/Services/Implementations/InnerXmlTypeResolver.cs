using System.Xml;
using FileParserService.Services.Interfaces;
using SharedModels.Models;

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
        if (document.DocumentElement == null)
        {
            throw new XmlException("Invalid InnerXml");
        }
        string rootName = document.DocumentElement.Name;
        return _innerXmlTypes[rootName];
    }
}
