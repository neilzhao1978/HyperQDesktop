using System;
using System.IO;
using System.Xml;

namespace Helper
{
	public class XmlHelper
	{
		private string _FilePath = string.Empty;
		private XmlDocument _xml;
		private XmlElement _element;
		private XmlDocument xmldocument;
		private static readonly XmlHelper Instance = new XmlHelper();

		public XmlDocument XmlDoc
		{
			get
			{
				return xmldocument;
			}
			set
			{
				xmldocument = value;
			}
		}

		public static XmlHelper GetInstance => Instance;

		private XmlHelper()
		{
		}

		public void open(string xmlFilePath)
		{
			if (!File.Exists(xmlFilePath))
			{
				throw new Exception("No such file " + xmlFilePath);
			}
			_FilePath = xmlFilePath;
			xmldocument = new XmlDocument();
			xmldocument.Load(_FilePath);
		}

		public XmlNode GetXmlNode(string xPath, XmlNamespaceManager xmlNamespaceManager)
		{
			try
			{
				XmlElement documentElement = xmldocument.DocumentElement;
				return documentElement.SelectSingleNode(xPath, xmlNamespaceManager);
			}
			catch (Exception ex)
			{
				string message = ex.Message;
				return null;
			}
		}

		public XmlNode GetXmlNode(string xPath)
		{
			try
			{
				XmlElement documentElement = xmldocument.DocumentElement;
				return documentElement.SelectSingleNode(xPath);
			}
			catch (Exception ex)
			{
				string message = ex.Message;
				return null;
			}
		}

		public XmlNodeList GetXmlNodeList(string xPath, XmlNamespaceManager xmlNamespaceManager)
		{
			try
			{
				return xmldocument.SelectNodes(xPath, xmlNamespaceManager);
			}
			catch (Exception)
			{
				return null;
			}
		}

		public XmlAttribute GetXmlAttribute(string xPath, string attributeName)
		{
			XmlAttribute foundAttribute = null;
			try
			{
				XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
				if (xmlNode != null && xmlNode.Attributes.Count > 0)
				{
					foundAttribute = xmlNode.Attributes[attributeName];
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return foundAttribute;
		}

		public XmlAttributeCollection GetNodeAttributes(string xPath)
		{
			XmlAttributeCollection attributes = null;
			try
			{
				XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
				if (xmlNode != null && xmlNode.Attributes.Count > 0)
				{
					attributes = xmlNode.Attributes;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return attributes;
		}

		public bool UpdateAttribute(string xPath, string attributeName, string value)
		{
			bool updated = false;
			try
			{
				XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
				if (xmlNode != null)
				{
					foreach (XmlAttribute attribute in xmlNode.Attributes)
					{
						if (attribute.Name.ToString().ToLower() == attributeName.ToLower())
						{
							updated = true;
							attribute.Value = value;
							xmldocument.Save(_FilePath);
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return updated;
		}

		public bool DeleteAttributes(string xPath)
		{
			bool deleted = false;
			try
			{
				XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
				if (xmlNode != null && xmlNode.Attributes.Count > 0)
				{
					xmlNode.Attributes.RemoveAll();
					xmldocument.Save(_FilePath);
					deleted = true;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return deleted;
		}

		public bool DeleteOneAttribute(string xPath, string attributeName)
		{
			bool deleted = false;
			XmlAttribute xmlAttribute = null;
			try
			{
				XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
				if (xmlNode != null)
				{
					if (xmlNode.Attributes.Count > 0)
					{
						foreach (XmlAttribute attribute in xmlNode.Attributes)
						{
							if (attribute.Name.ToLower() == attributeName.ToLower())
							{
								xmlAttribute = attribute;
								break;
							}
						}
					}
					if (xmlAttribute != null)
					{
						xmlNode.Attributes.Remove(xmlAttribute);
						xmldocument.Save(_FilePath);
						deleted = true;
					}
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return deleted;
		}

		public bool AddAttribute(string xPath, string attributeName, string value)
		{
			bool added = false;
			try
			{
				XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
				if (xmlNode != null)
				{
					if (xmlNode.Attributes.Count > 0)
					{
						foreach (XmlAttribute attribute in xmlNode.Attributes)
						{
							if (attribute.Name.ToLower() == attributeName.ToLower())
							{
								return true;
							}
						}
					}
					XmlAttribute xmlAttribute2 = xmldocument.CreateAttribute(attributeName);
					xmlAttribute2.Value = value;
					xmlNode.Attributes.Append(xmlAttribute2);
					xmldocument.Save(_FilePath);
					added = true;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return added;
		}

		public bool AddNode(string xPath, string nodeName, string innerText)
		{
			bool added = false;
			bool nodeExists = false;
			try
			{
				XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
				if (xmlNode != null)
				{
					nodeExists = true;
				}
				if (!nodeExists)
				{
					XmlElement xmlElement = xmldocument.CreateElement(nodeName);
					xmlElement.InnerText = innerText;
					xmlNode.AppendChild(xmlElement);
					added = true;
					xmldocument.Save(_FilePath);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return added;
		}

		public bool UpdateNode(string xPath, string nodeName, string innerText)
		{
			bool updated = false;
			bool nodeExists = false;
			XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
			try
			{
				if (xmlNode != null)
				{
					nodeExists = true;
				}
				if (!nodeExists)
				{
					xmlNode.InnerText = innerText;
					updated = true;
					xmldocument.Save(_FilePath);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return updated;
		}

		public bool deleteNode(string xPath, string nodeName)
		{
			bool deleted = false;
			try
			{
				XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
				if (xmlNode != null)
				{
					if (xmlNode.HasChildNodes)
					{
						deleted = false;
					}
					else
					{
						xmlNode.ParentNode.RemoveChild(xmlNode);
						deleted = true;
						xmldocument.Save(_FilePath);
					}
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return deleted;
		}

		public bool UpdateChildNode(string xPath, string nodeName, string childName, string innerText)
		{
			bool updated = false;
			try
			{
				XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
				if (xmlNode != null)
				{
					foreach (XmlNode childNode in xmlNode.ChildNodes)
					{
						if (childNode.Name.ToLower() == childName.ToLower())
						{
							childNode.InnerText = innerText;
							xmldocument.Save(_FilePath);
							updated = true;
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return updated;
		}

		private void CreateXMLElement()
		{
			_xml = new XmlDocument();
			if (File.Exists(_FilePath))
			{
				_xml.Load(_FilePath);
			}
			_element = _xml.DocumentElement;
		}

		public void Save()
		{
			_xml.Save(_FilePath);
		}

		public static bool CreateXmlDocument(string xmlFileName, string rootNodeName, string version, string encoding, string standalone)
		{
			bool created = false;
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				XmlDeclaration newChild = xmlDocument.CreateXmlDeclaration(version, encoding, standalone);
				XmlNode newChild2 = xmlDocument.CreateElement(rootNodeName);
				xmlDocument.AppendChild(newChild);
				xmlDocument.AppendChild(newChild2);
				xmlDocument.Save(xmlFileName);
				return true;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
	}
}
