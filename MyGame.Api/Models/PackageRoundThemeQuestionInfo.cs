using System.Xml.Serialization;

namespace MyGame.Api.Models
{
    [XmlRoot(ElementName = "info")]
    public class PackageRoundThemeQuestionInfo
    {
        [XmlElement(ElementName = "comments")]
        public string Comments { get; set; }
    }
}
