using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName = "right")]
public class XmlRight
{
    [XmlElement(ElementName = "answer")] public List<XmlAnswer> Answer { get; set; } = [];
}