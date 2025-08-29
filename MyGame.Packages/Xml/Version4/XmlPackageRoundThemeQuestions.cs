using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version4;

[XmlRoot(ElementName = "questions")]
public class XmlPackageRoundThemeQuestions
{
    [XmlElement(ElementName = "question")]
    public List<XmlPackageRoundThemeQuestion> Question { get; set; } = [];
}