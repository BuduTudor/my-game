using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version4;

[XmlRoot(ElementName = "question")]
public class XmlPackageRoundThemeQuestion
{
    [XmlElement(ElementName = "scenario")]
    public XmlPackageRoundThemeQuestionScenario Scenario { get; set; } = new();

    [XmlElement(ElementName = "right")]
    public XmlPackageRoundThemeQuestionRight Right { get; set; } = new();

    [XmlAttribute(AttributeName = "price")]
    public int Price { get; set; }

    [XmlElement(ElementName = "type")]
    public XmlPackageRoundThemeQuestionType Type { get; set; } = new();

    [XmlElement(ElementName = "info")]
    public XmlPackageRoundThemeQuestionInfo Info { get; set; } = new();
}