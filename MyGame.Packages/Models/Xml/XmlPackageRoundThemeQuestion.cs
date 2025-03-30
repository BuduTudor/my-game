using System.Xml.Serialization;

namespace MyGame.Packages.Models.Xml;

[XmlRoot(ElementName = "question")]
public class XmlPackageRoundThemeQuestion
{

    [XmlElement(ElementName = "scenario")]
    public XmlPackageRoundThemeQuestionScenario Scenario { get; set; } = new();

    [XmlElement(ElementName = "right")]
    public XmlPackageRoundThemeQuestionRight Right { get; set; }

    [XmlAttribute(AttributeName = "price")]
    public int Price { get; set; }

    [XmlElement(ElementName = "type")]
    public XmlPackageRoundThemeQuestionType Type { get; set; }

    [XmlElement(ElementName = "info")]
    public XmlPackageRoundThemeQuestionInfo Info { get; set; }
}