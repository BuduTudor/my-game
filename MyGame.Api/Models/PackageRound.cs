using System.Xml.Serialization;

namespace MyGame.Api.Models
{
    [XmlRoot(ElementName = "round")]
    public class PackageRound
    {
        [XmlElement(ElementName = "themes")]
        public PackageRoundThemes Themes { get; set; }

        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        [XmlAttribute(AttributeName = "type")]
        public string Type { get; set; }
    }
}