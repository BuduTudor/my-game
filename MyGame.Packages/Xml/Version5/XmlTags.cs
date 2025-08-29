using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName = "tags")]
public class XmlTags
{
    [XmlElement(ElementName = "tag")] public List<string> Tag { get; set; } = [];
}