using System.Xml.Serialization;

namespace MyGame.Api.Models
{
	[XmlRoot(ElementName = "info")]
	public class PackageInfo
	{

		[XmlElement(ElementName = "authors")]
		public PackageAuthors Authors { get; set; }
	}
}
