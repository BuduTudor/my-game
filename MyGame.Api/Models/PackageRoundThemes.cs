using System.Xml.Serialization;

namespace MyGame.Api.Models
{
    [XmlRoot(ElementName = "themes")]
    public class PackageRoundThemes
    {

        [XmlElement(ElementName = "theme")]
        public List<PackageRoundTheme> Theme { get; set; } = new List<PackageRoundTheme>();
    }
}