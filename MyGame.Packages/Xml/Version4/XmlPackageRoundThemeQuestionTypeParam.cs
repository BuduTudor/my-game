using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version4;

[XmlRoot(ElementName = "param")]
public class XmlPackageRoundThemeQuestionTypeParam
{
    [XmlAttribute(AttributeName = "name")]
    public string Name { get; set; } = string.Empty;

    [XmlText]
    public string Value { get; set; } = string.Empty;
}