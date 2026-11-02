using System;
using System.Collections;
using System.Xml;
using log4net;

namespace Persistence;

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
		XmlDataObject xmlObj = (XmlDataObject)_xmlObjectAdaptors[dataTypeName];
		if (xmlObj == null)
		{
			string text = dataNamespace + ".Xml";
			string typeName = "Xml" + dataTypeName;
			xmlObj = (XmlDataObject)Activator.CreateInstance(Type.GetType(text + "." + typeName));
			_xmlObjectAdaptors[dataTypeName] = xmlObj;
		}
		return xmlObj;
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
		string val = xmlReader.Value;
		if (name.Equals("type"))
		{
			dataObj = CreateDataObject(val);
			Hashtable values = dataObj.GetValues();
			while (xmlReader.Read() && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				if (xmlReader.NodeType == XmlNodeType.Element)
				{
					string paramName = xmlReader.Name;
					Hashtable att = new Hashtable();
					while (xmlReader.MoveToNextAttribute())
					{
						att.Add(xmlReader.Name, xmlReader.Value);
					}
					string type = (string)att["type"];
					object value = ParseString(type, (string)att["val"], (string)att["arrType"]);
					values[paramName] = value;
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
		BaseDataObject dataObj = (BaseDataObject)_dataObjectAdaptors[typename];
		if (dataObj == null)
		{
			dataObj = (BaseDataObject)Activator.CreateInstance(Type.GetType(typename));
			_dataObjectAdaptors[typename] = dataObj;
		}
		return dataObj.CreateInstance();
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
		string[] stringArr = value.Split(' ');
		switch ((DBField.SaveType)Enum.Parse(typeof(DBField.SaveType), arrayType))
		{
		case DBField.SaveType.Double:
		{
			double[] doubleArr = new double[stringArr.Length];
			for (int j = 0; j < stringArr.Length; j++)
			{
				if (stringArr[j].Equals("NaN"))
				{
					doubleArr[j] = double.NaN;
				}
				else
				{
					doubleArr[j] = double.Parse(stringArr[j], SaveLocalization.SAVED_CULTURE);
				}
			}
			return doubleArr;
		}
		case DBField.SaveType.Float:
		{
			float[] floatArr = new float[stringArr.Length];
			for (int l = 0; l < stringArr.Length; l++)
			{
				if (stringArr[l].Equals("NaN"))
				{
					floatArr[l] = float.NaN;
				}
				else
				{
					floatArr[l] = float.Parse(stringArr[l], SaveLocalization.SAVED_CULTURE);
				}
			}
			return floatArr;
		}
		case DBField.SaveType.Int:
		{
			int[] intArr = new int[stringArr.Length];
			for (int k = 0; k < stringArr.Length; k++)
			{
				intArr[k] = int.Parse(stringArr[k], SaveLocalization.SAVED_CULTURE);
			}
			return intArr;
		}
		case DBField.SaveType.Short:
		{
			short[] shortArr = new short[stringArr.Length];
			for (int i = 0; i < stringArr.Length; i++)
			{
				shortArr[i] = short.Parse(stringArr[i], SaveLocalization.SAVED_CULTURE);
			}
			return shortArr;
		}
		default:
			return null;
		}
	}
}
