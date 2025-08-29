using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName="params")]
public class XmlParams
{
    [XmlElement(ElementName = "param")] public List<XmlParam> Params { get; set; } = [];
}