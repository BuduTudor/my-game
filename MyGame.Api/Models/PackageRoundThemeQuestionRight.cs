using System.Xml.Serialization;

namespace MyGame.Api.Models
{
	[XmlRoot(ElementName = "right")]
	public class PackageRoundThemeQuestionRight
	{

		[XmlElement(ElementName = "answer")]
		public string Answer { get; set; }
	}
}