using System.Xml.Serialization;

namespace FileParserService.Models;

[XmlRoot("InstrumentStatus")]
public class InstrumentStatus
{
    [XmlElement("PackageID")]
    public string PackageId { get; set; } = string.Empty;
    
    [XmlElement("DeviceStatus")]
    public List<DeviceStatus> DeviceStatuses { get; set; } = new List<DeviceStatus>();
}
