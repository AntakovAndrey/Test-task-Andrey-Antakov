using System.Xml.Serialization;

namespace FileParserService.Models;

public class DeviceStatus
{
    [XmlElement("ModuleCategoryID")]
    public string ModuleCategoryId { get; set; } = string.Empty;
    [XmlElement("IndexWithinRole")]
    public int IndexWithinRole { get; set; }
    [XmlElement("RapidControlStatus")]
    public string RapidControlStatus { get; set; } = string.Empty;
    
    public CombinedDeviceStatus CombinedDeviceStatus { get; set; } = null!;
}
