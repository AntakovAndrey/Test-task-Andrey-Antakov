namespace FileParserService.Services.Interfaces;

public interface IInnerXmlTypeResolver
{
    public Type ResolveInnerXmlType(string innerXml);
}
