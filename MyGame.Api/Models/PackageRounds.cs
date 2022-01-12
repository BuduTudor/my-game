using System.Xml.Serialization;

namespace MyGame.Api.Models
{
    [XmlRoot(ElementName = "rounds")]
    public class PackageRounds
    {
        [XmlElement(ElementName = "round")]
        public List<PackageRound> Round { get; set; } = new List<PackageRound>();
    }
}