using System.Xml.Serialization;

namespace MyGame.Api.Models;

[XmlRoot(ElementName = "questions")]
public class XmlPackageRoundThemeQuestions
{
    [XmlElement(ElementName = "question")]
    public List<XmlPackageRoundThemeQuestion> Question { get; set; } = new List<XmlPackageRoundThemeQuestion>();
}