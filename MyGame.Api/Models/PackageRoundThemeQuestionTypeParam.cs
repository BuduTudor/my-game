using System.Xml.Serialization;

namespace MyGame.Api.Models
{
	[XmlRoot(ElementName = "param")]
	public class PackageRoundThemeQuestionTypeParam
	{
		[XmlAttribute(AttributeName = "name")]
		public string Name { get; set; }

		[XmlText]
        public string Value { get; set; }
    }
}