using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Persistence
{
	public class XmlDataObject
	{
		protected string _xmlTag;

		protected string _typename;

		protected List<DBField> _parameters;

		private static Hashtable _dataObjectAdaptors = new Hashtable();

		public XmlDataObject()
		{
			_parameters = new List<DBField>();
			UpdateParameters();
		}

		protected virtual void UpdateParameters()
		{
			DBField item = new DBField("UniqueId", "String", isReference: false, indexKey: true, primaryKey: true, append: false, DBField.SaveType.None, 36);
			_parameters.Add(item);
			DBField item2 = new DBField("Created", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item2);
			DBField item3 = new DBField("Modified", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item3);
		}

		public bool WriteObject(BaseDataObject dataObj, XmlWriter xmlWriter)
		{
			xmlWriter.WriteStartElement(_xmlTag);
			xmlWriter.WriteAttributeString("type", _typename);
			if (!AppendObject(dataObj, ref xmlWriter))
			{
				return false;
			}
			xmlWriter.WriteEndElement();
			return true;
		}

		private bool AppendObject(BaseDataObject dataObj, ref XmlWriter xmlWriter)
		{
			Hashtable values = dataObj.GetValues();
			IEnumerator enumerator = _parameters.GetEnumerator();
			while (enumerator.MoveNext())
			{
				DBField dBField = (DBField)enumerator.Current;
				if (dBField.RefSaveType != 0)
				{
					object obj = values[dBField.FieldName];
					if (obj != null)
					{
						string arrStr = GetArrStr(obj, dBField.RefSaveType);
						if (arrStr != null)
						{
							xmlWriter.WriteStartElement(dBField.FieldName);
							xmlWriter.WriteAttributeString("type", "array");
							xmlWriter.WriteAttributeString("arrType", dBField.RefSaveType.ToString());
							xmlWriter.WriteAttributeString("val", arrStr.ToString());
							xmlWriter.WriteEndElement();
						}
					}
				}
				else
				{
					object obj2 = values[dBField.FieldName];
					if (obj2 != null)
					{
						xmlWriter.WriteStartElement(dBField.FieldName);
						string value = ((string.Compare(dBField.ValueType, "DATETIME") != 0) ? Convert.ToString(obj2, SaveLocalization.SAVED_CULTURE) : ((DateTime)obj2).ToString("yyyy-MM-dd HH:mm:ss", SaveLocalization.SAVED_CULTURE));
						xmlWriter.WriteAttributeString("type", dBField.ValueType);
						xmlWriter.WriteAttributeString("val", value);
						xmlWriter.WriteEndElement();
					}
				}
			}
			return true;
		}

		private string GetArrStr(object val, DBField.SaveType saveType)
		{
			StringBuilder stringBuilder = new StringBuilder(2000);
			string format = "{0} ";
			switch (saveType)
			{
			case DBField.SaveType.Int:
			{
				int[] array3 = (int[])val;
				if (array3 != null)
				{
					for (int k = 0; k < array3.Length; k++)
					{
						stringBuilder.AppendFormat(format, array3[k].ToString(SaveLocalization.SAVED_CULTURE));
					}
				}
				break;
			}
			case DBField.SaveType.Float:
			{
				float[] array2 = (float[])val;
				if (array2 != null)
				{
					for (int j = 0; j < array2.Length; j++)
					{
						stringBuilder.AppendFormat(format, array2[j].ToString(SaveLocalization.SAVED_CULTURE));
					}
				}
				break;
			}
			case DBField.SaveType.Double:
			{
				double[] array4 = (double[])val;
				if (array4 != null)
				{
					for (int l = 0; l < array4.Length; l++)
					{
						stringBuilder.AppendFormat(format, array4[l].ToString(SaveLocalization.SAVED_CULTURE));
					}
				}
				break;
			}
			case DBField.SaveType.Short:
			{
				short[] array = (short[])val;
				if (array != null)
				{
					for (int i = 0; i < array.Length; i++)
					{
						stringBuilder.AppendFormat(format, array[i].ToString(SaveLocalization.SAVED_CULTURE));
					}
				}
				break;
			}
			}
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				return stringBuilder.ToString();
			}
			return null;
		}
	}
}
