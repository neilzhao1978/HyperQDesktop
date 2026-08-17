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
			using (XmlReader xmlReader = XmlReader.Create(filename))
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
			xmlDocument.Load(filename);
			return xmlDocument.SelectSingleNode(xpath)?.InnerText;
		}
	}
}
