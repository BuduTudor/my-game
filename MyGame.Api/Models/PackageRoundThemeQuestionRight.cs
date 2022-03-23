using System.Xml.Serialization;

namespace MyGame.Api.Models
{
	[XmlRoot(ElementName = "right")]
	public class PackageRoundThemeQuestionRight
	{

		[XmlElement(ElementName = "answer")]
		public List<string> Answer { get; set; }
	}
}