using System.IO;
using System.Xml;

namespace CommonUtils
{
	public class XmlHelper
	{
		public static XmlElement GetElement(string xml)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(xml);
			return xmlDocument.DocumentElement;
		}

		public static string GetRootElement(string filename)
		{
			using (FileStream stream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
			using (XmlReader xmlReader = XmlReader.Create(stream))
			{
				while (xmlReader.Read())
				{
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						return xmlReader.Name;
					}
				}
			}
			return null;
		}

		public static string GetString(string filename, string xpath)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (FileStream stream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
			{
				xmlDocument.Load(stream);
			}
			return xmlDocument.SelectSingleNode(xpath)?.InnerText;
		}
	}
}
