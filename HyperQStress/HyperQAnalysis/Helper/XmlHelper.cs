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
			XmlAttribute result = null;
			try
			{
				XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
				if (xmlNode != null && xmlNode.Attributes.Count > 0)
				{
					result = xmlNode.Attributes[attributeName];
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		public XmlAttributeCollection GetNodeAttributes(string xPath)
		{
			XmlAttributeCollection result = null;
			try
			{
				XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
				if (xmlNode != null && xmlNode.Attributes.Count > 0)
				{
					result = xmlNode.Attributes;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		public bool UpdateAttribute(string xPath, string attributeName, string value)
		{
			bool result = false;
			try
			{
				XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
				if (xmlNode != null)
				{
					foreach (XmlAttribute attribute in xmlNode.Attributes)
					{
						if (attribute.Name.ToString().ToLower() == attributeName.ToLower())
						{
							result = true;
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
			return result;
		}

		public bool DeleteAttributes(string xPath)
		{
			bool result = false;
			try
			{
				XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
				if (xmlNode != null && xmlNode.Attributes.Count > 0)
				{
					xmlNode.Attributes.RemoveAll();
					xmldocument.Save(_FilePath);
					result = true;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		public bool DeleteOneAttribute(string xPath, string attributeName)
		{
			bool result = false;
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
						result = true;
					}
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		public bool AddAttribute(string xPath, string attributeName, string value)
		{
			bool result = false;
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
					result = true;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		public bool AddNode(string xPath, string nodeName, string innerText)
		{
			bool result = false;
			bool flag = false;
			try
			{
				XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
				if (xmlNode != null)
				{
					flag = true;
				}
				if (!flag)
				{
					XmlElement xmlElement = xmldocument.CreateElement(nodeName);
					xmlElement.InnerText = innerText;
					xmlNode.AppendChild(xmlElement);
					result = true;
					xmldocument.Save(_FilePath);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		public bool UpdateNode(string xPath, string nodeName, string innerText)
		{
			bool result = false;
			bool flag = false;
			XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
			try
			{
				if (xmlNode != null)
				{
					flag = true;
				}
				if (!flag)
				{
					xmlNode.InnerText = innerText;
					result = true;
					xmldocument.Save(_FilePath);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		public bool deleteNode(string xPath, string nodeName)
		{
			bool result = false;
			try
			{
				XmlNode xmlNode = xmldocument.SelectSingleNode(xPath);
				if (xmlNode != null)
				{
					if (xmlNode.HasChildNodes)
					{
						result = false;
					}
					else
					{
						xmlNode.ParentNode.RemoveChild(xmlNode);
						result = true;
						xmldocument.Save(_FilePath);
					}
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		public bool UpdateChildNode(string xPath, string nodeName, string childName, string innerText)
		{
			bool result = false;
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
							result = true;
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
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
			bool flag = false;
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
