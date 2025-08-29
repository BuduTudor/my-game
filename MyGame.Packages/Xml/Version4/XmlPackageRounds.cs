using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version4;

[XmlRoot(ElementName = "rounds")]
public class XmlPackageRounds
{
    [XmlElement(ElementName = "round")]
    public List<XmlPackageRound> Round { get; set; } = [];
}