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
			XmlDataObject xmlDataObject = (XmlDataObject)_xmlObjectAdaptors[dataTypeName];
			if (xmlDataObject == null)
			{
				string text = dataNamespace + ".Xml";
				string text2 = "Xml" + dataTypeName;
				xmlDataObject = (XmlDataObject)Activator.CreateInstance(Type.GetType(text + "." + text2));
				_xmlObjectAdaptors[dataTypeName] = xmlDataObject;
			}
			return xmlDataObject;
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
						string name2 = xmlReader.Name;
						Hashtable hashtable = new Hashtable();
						while (xmlReader.MoveToNextAttribute())
						{
							hashtable.Add(xmlReader.Name, xmlReader.Value);
						}
						string type = (string)hashtable["type"];
						object value2 = ParseString(type, (string)hashtable["val"], (string)hashtable["arrType"]);
						values[name2] = value2;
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
			BaseDataObject baseDataObject = (BaseDataObject)_dataObjectAdaptors[typename];
			if (baseDataObject == null)
			{
				baseDataObject = (BaseDataObject)Activator.CreateInstance(Type.GetType(typename));
				_dataObjectAdaptors[typename] = baseDataObject;
			}
			return baseDataObject.CreateInstance();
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
			string[] array = value.Split(' ');
			switch ((DBField.SaveType)Enum.Parse(typeof(DBField.SaveType), arrayType))
			{
			case DBField.SaveType.Double:
			{
				double[] array4 = new double[array.Length];
				for (int k = 0; k < array.Length; k++)
				{
					if (array[k].Equals("NaN"))
					{
						array4[k] = double.NaN;
					}
					else
					{
						array4[k] = double.Parse(array[k], SaveLocalization.SAVED_CULTURE);
					}
				}
				return array4;
			}
			case DBField.SaveType.Float:
			{
				float[] array3 = new float[array.Length];
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j].Equals("NaN"))
					{
						array3[j] = float.NaN;
					}
					else
					{
						array3[j] = float.Parse(array[j], SaveLocalization.SAVED_CULTURE);
					}
				}
				return array3;
			}
			case DBField.SaveType.Int:
			{
				int[] array5 = new int[array.Length];
				for (int l = 0; l < array.Length; l++)
				{
					array5[l] = int.Parse(array[l], SaveLocalization.SAVED_CULTURE);
				}
				return array5;
			}
			case DBField.SaveType.Short:
			{
				short[] array2 = new short[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = short.Parse(array[i], SaveLocalization.SAVED_CULTURE);
				}
				return array2;
			}
			default:
				return null;
			}
		}
	}
}
