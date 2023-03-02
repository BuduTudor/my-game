using System.Xml.Serialization;

namespace MyGame.Api.Models;

[XmlRoot(ElementName = "rounds")]
public class XmlPackageRounds
{
    [XmlElement(ElementName = "round")]
    public List<XmlPackageRound> Round { get; set; } = new List<XmlPackageRound>();
}