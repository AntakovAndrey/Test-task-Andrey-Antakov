using System.Xml.Serialization;

namespace FileParserService.Models;

public class CombinedDeviceStatus
{
    [XmlElement("ModuleState")]
    public string ModuleState { get; set; } = string.Empty;
    [XmlElement("IsBusy")]
    public string IsBusy { get; set; } = string.Empty;
    [XmlElement("IsReady")]
    public string IsReady { get; set; } = string.Empty;
    [XmlElement("IsError")]
    public string IsError { get; set; } = string.Empty;
    [XmlElement("KeyLock")]
    public string KeyLock {get; set;} = string.Empty;
}
