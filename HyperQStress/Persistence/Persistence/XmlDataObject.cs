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
			DBField uniqueIdField = new DBField("UniqueId", "String", isReference: false, indexKey: true, primaryKey: true, append: false, DBField.SaveType.None, 36);
			_parameters.Add(uniqueIdField);
			DBField createdField = new DBField("Created", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(createdField);
			DBField modifiedField = new DBField("Modified", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(modifiedField);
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
				DBField field = (DBField)enumerator.Current;
				if (field.RefSaveType != 0)
				{
					object refFieldValue = values[field.FieldName];
					if (refFieldValue != null)
					{
						string arrStr = GetArrStr(refFieldValue, field.RefSaveType);
						if (arrStr != null)
						{
							xmlWriter.WriteStartElement(field.FieldName);
							xmlWriter.WriteAttributeString("type", "array");
							xmlWriter.WriteAttributeString("arrType", field.RefSaveType.ToString());
							xmlWriter.WriteAttributeString("val", arrStr.ToString());
							xmlWriter.WriteEndElement();
						}
					}
				}
				else
				{
					object fieldValue = values[field.FieldName];
					if (fieldValue != null)
					{
						xmlWriter.WriteStartElement(field.FieldName);
						string value = ((string.Compare(field.ValueType, "DATETIME") != 0) ? Convert.ToString(fieldValue, SaveLocalization.SAVED_CULTURE) : ((DateTime)fieldValue).ToString("yyyy-MM-dd HH:mm:ss", SaveLocalization.SAVED_CULTURE));
						xmlWriter.WriteAttributeString("type", field.ValueType);
						xmlWriter.WriteAttributeString("val", value);
						xmlWriter.WriteEndElement();
					}
				}
			}
			return true;
		}

		private string GetArrStr(object val, DBField.SaveType saveType)
		{
			StringBuilder arrBuilder = new StringBuilder(2000);
			string format = "{0} ";
			switch (saveType)
			{
			case DBField.SaveType.Int:
			{
				int[] intValues = (int[])val;
				if (intValues != null)
				{
					for (int k = 0; k < intValues.Length; k++)
					{
						arrBuilder.AppendFormat(format, intValues[k].ToString(SaveLocalization.SAVED_CULTURE));
					}
				}
				break;
			}
			case DBField.SaveType.Float:
			{
				float[] floatValues = (float[])val;
				if (floatValues != null)
				{
					for (int j = 0; j < floatValues.Length; j++)
					{
						arrBuilder.AppendFormat(format, floatValues[j].ToString(SaveLocalization.SAVED_CULTURE));
					}
				}
				break;
			}
			case DBField.SaveType.Double:
			{
				double[] doubleValues = (double[])val;
				if (doubleValues != null)
				{
					for (int l = 0; l < doubleValues.Length; l++)
					{
						arrBuilder.AppendFormat(format, doubleValues[l].ToString(SaveLocalization.SAVED_CULTURE));
					}
				}
				break;
			}
			case DBField.SaveType.Short:
			{
				short[] shortValues = (short[])val;
				if (shortValues != null)
				{
					for (int i = 0; i < shortValues.Length; i++)
					{
						arrBuilder.AppendFormat(format, shortValues[i].ToString(SaveLocalization.SAVED_CULTURE));
					}
				}
				break;
			}
			}
			if (arrBuilder.Length != 0)
			{
				arrBuilder.Remove(arrBuilder.Length - 1, 1);
				return arrBuilder.ToString();
			}
			return null;
		}
	}
}
