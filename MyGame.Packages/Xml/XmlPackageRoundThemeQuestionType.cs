using System.Xml.Serialization;

namespace MyGame.Packages.Xml;

[XmlRoot(ElementName = "type")]
public class XmlPackageRoundThemeQuestionType
{
    [XmlAttribute(AttributeName = "name")]
    public string Name { get; set; } = string.Empty;

    [XmlElement(ElementName = "param")]
    public List<XmlPackageRoundThemeQuestionTypeParam> Param { get; set; } = [];
}