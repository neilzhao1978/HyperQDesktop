using System;
using System.Collections;
using System.Xml;
using log4net;

namespace Persistence
{
	public class XmlLayer
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(XmlLayer));
		private static XmlLayer _xml = null;
		private Hashtable _xmlObjectAdaptors;
		private Hashtable _dataObjectAdaptors;

		public static XmlLayer GetInstance()
		{
			if (_xml == null)
			{
				_xml = new XmlLayer();
			}
			return _xml;
		}

		private XmlLayer()
		{
			_xmlObjectAdaptors = new Hashtable();
			_dataObjectAdaptors = new Hashtable();
		}

		public bool Export(BaseDataObject dataObj, XmlWriter xmlWriter)
		{
			return GetObjectAdapter(dataObj.GetType()).WriteObject(dataObj, xmlWriter);
		}

		private XmlDataObject GetObjectAdapter(string dataTypeName, string dataNamespace)
		{
			XmlDataObject xmlAdaptor = (XmlDataObject)_xmlObjectAdaptors[dataTypeName];
			if (xmlAdaptor == null)
			{
				string xmlNamespace = dataNamespace + ".Xml";
				string xmlClassName = "Xml" + dataTypeName;
				xmlAdaptor = (XmlDataObject)Activator.CreateInstance(Type.GetType(xmlNamespace + "." + xmlClassName));
				_xmlObjectAdaptors[dataTypeName] = xmlAdaptor;
			}
			return xmlAdaptor;
		}

		private XmlDataObject GetObjectAdapter(Type dataType)
		{
			return GetObjectAdapter(dataType.Name, dataType.Namespace);
		}

		public bool ReadObject(XmlReader xmlReader, out BaseDataObject dataObj)
		{
			_ = xmlReader.Name;
			xmlReader.MoveToNextAttribute();
			string name = xmlReader.Name;
			string value = xmlReader.Value;
			if (name.Equals("type"))
			{
				dataObj = CreateDataObject(value);
				Hashtable values = dataObj.GetValues();
				while (xmlReader.Read() && xmlReader.NodeType != XmlNodeType.EndElement)
				{
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						string fieldName = xmlReader.Name;
						Hashtable attributes = new Hashtable();
						while (xmlReader.MoveToNextAttribute())
						{
							attributes.Add(xmlReader.Name, xmlReader.Value);
						}
						string type = (string)attributes["type"];
						object fieldValue = ParseString(type, (string)attributes["val"], (string)attributes["arrType"]);
						values[fieldName] = fieldValue;
					}
				}
				dataObj.UpdateProperties();
				return true;
			}
			dataObj = null;
			return false;
		}

		private BaseDataObject CreateDataObject(string typename)
		{
			BaseDataObject dataObjPrototype = (BaseDataObject)_dataObjectAdaptors[typename];
			if (dataObjPrototype == null)
			{
				dataObjPrototype = (BaseDataObject)Activator.CreateInstance(Type.GetType(typename));
				_dataObjectAdaptors[typename] = dataObjPrototype;
			}
			return dataObjPrototype.CreateInstance();
		}

		private object ParseString(string type, string value, string arrayType)
		{
			if (type == null || value == null)
			{
				return null;
			}
			if (type.Equals("String"))
			{
				return value;
			}
			if (type.Equals("INTEGER"))
			{
				return int.Parse(value, SaveLocalization.SAVED_CULTURE);
			}
			if (type.Equals("FLOAT"))
			{
				return float.Parse(value, SaveLocalization.SAVED_CULTURE);
			}
			if (type.Equals("BOOLEAN"))
			{
				return bool.Parse(value);
			}
			if (type.Equals("DOUBLE"))
			{
				return double.Parse(value, SaveLocalization.SAVED_CULTURE);
			}
			if (type.Equals("DATETIME"))
			{
				return DateTime.Parse(value, SaveLocalization.SAVED_CULTURE);
			}
			if (type.Equals("array"))
			{
				return ParseArray(value, arrayType);
			}
			return null;
		}

		private static object ParseArray(string value, string arrayType)
		{
			string[] tokens = value.Split(' ');
			switch ((DBField.SaveType)Enum.Parse(typeof(DBField.SaveType), arrayType))
			{
			case DBField.SaveType.Double:
			{
				double[] doubleValues = new double[tokens.Length];
				for (int k = 0; k < tokens.Length; k++)
				{
					if (tokens[k].Equals("NaN"))
					{
						doubleValues[k] = double.NaN;
					}
					else
					{
						doubleValues[k] = double.Parse(tokens[k], SaveLocalization.SAVED_CULTURE);
					}
				}
				return doubleValues;
			}
			case DBField.SaveType.Float:
			{
				float[] floatValues = new float[tokens.Length];
				for (int j = 0; j < tokens.Length; j++)
				{
					if (tokens[j].Equals("NaN"))
					{
						floatValues[j] = float.NaN;
					}
					else
					{
						floatValues[j] = float.Parse(tokens[j], SaveLocalization.SAVED_CULTURE);
					}
				}
				return floatValues;
			}
			case DBField.SaveType.Int:
			{
				int[] intValues = new int[tokens.Length];
				for (int l = 0; l < tokens.Length; l++)
				{
					intValues[l] = int.Parse(tokens[l], SaveLocalization.SAVED_CULTURE);
				}
				return intValues;
			}
			case DBField.SaveType.Short:
			{
				short[] shortValues = new short[tokens.Length];
				for (int i = 0; i < tokens.Length; i++)
				{
					shortValues[i] = short.Parse(tokens[i], SaveLocalization.SAVED_CULTURE);
				}
				return shortValues;
			}
			default:
				return null;
			}
		}
	}
}
