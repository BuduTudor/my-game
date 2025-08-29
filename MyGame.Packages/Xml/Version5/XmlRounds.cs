using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName = "rounds")]
public class XmlRounds
{
    [XmlElement(ElementName = "round")] public List<XmlRound> Round { get; set; } = [];
}