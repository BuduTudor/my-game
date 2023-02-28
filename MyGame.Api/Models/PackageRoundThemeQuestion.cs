using System.Xml.Serialization;

namespace MyGame.Api.Models;

[XmlRoot(ElementName = "question")]
public class PackageRoundThemeQuestion
{

    [XmlElement(ElementName = "scenario")]
    public PackageRoundThemeQuestionScenario Scenario { get; set; }

    [XmlElement(ElementName = "right")]
    public PackageRoundThemeQuestionRight Right { get; set; }

    [XmlAttribute(AttributeName = "price")]
    public int Price { get; set; }

    [XmlElement(ElementName = "type")]
    public PackageRoundThemeQuestionType Type { get; set; }

    [XmlElement(ElementName = "info")]
    public PackageRoundThemeQuestionInfo Info { get; set; }
}