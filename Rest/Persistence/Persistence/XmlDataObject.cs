using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Persistence;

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
		DBField field0 = new DBField("UniqueId", "String", isReference: false, indexKey: true, primaryKey: true, append: false, DBField.SaveType.None, 36);
		_parameters.Add(field0);
		DBField field1 = new DBField("Created", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field1);
		DBField field2 = new DBField("Modified", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field2);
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
		IEnumerator iter = _parameters.GetEnumerator();
		while (iter.MoveNext())
		{
			DBField field = (DBField)iter.Current;
			if (field.RefSaveType != 0)
			{
				object val = values[field.FieldName];
				if (val != null)
				{
					string strval = GetArrStr(val, field.RefSaveType);
					if (strval != null)
					{
						xmlWriter.WriteStartElement(field.FieldName);
						xmlWriter.WriteAttributeString("type", "array");
						xmlWriter.WriteAttributeString("arrType", field.RefSaveType.ToString());
						xmlWriter.WriteAttributeString("val", strval.ToString());
						xmlWriter.WriteEndElement();
					}
				}
			}
			else
			{
				object val2 = values[field.FieldName];
				if (val2 != null)
				{
					xmlWriter.WriteStartElement(field.FieldName);
					string strval2 = ((string.Compare(field.ValueType, "DATETIME") != 0) ? Convert.ToString(val2, SaveLocalization.SAVED_CULTURE) : ((DateTime)val2).ToString("yyyy-MM-dd HH:mm:ss", SaveLocalization.SAVED_CULTURE));
					xmlWriter.WriteAttributeString("type", field.ValueType);
					xmlWriter.WriteAttributeString("val", strval2);
					xmlWriter.WriteEndElement();
				}
			}
		}
		return true;
	}

	private string GetArrStr(object val, DBField.SaveType saveType)
	{
		StringBuilder valStr = new StringBuilder(2000);
		string format = "{0} ";
		switch (saveType)
		{
		case DBField.SaveType.Int:
		{
			int[] vali = (int[])val;
			if (vali != null)
			{
				for (int k = 0; k < vali.Length; k++)
				{
					valStr.AppendFormat(format, vali[k].ToString(SaveLocalization.SAVED_CULTURE));
				}
			}
			break;
		}
		case DBField.SaveType.Float:
		{
			float[] valf = (float[])val;
			if (valf != null)
			{
				for (int l = 0; l < valf.Length; l++)
				{
					valStr.AppendFormat(format, valf[l].ToString(SaveLocalization.SAVED_CULTURE));
				}
			}
			break;
		}
		case DBField.SaveType.Double:
		{
			double[] vald = (double[])val;
			if (vald != null)
			{
				for (int j = 0; j < vald.Length; j++)
				{
					valStr.AppendFormat(format, vald[j].ToString(SaveLocalization.SAVED_CULTURE));
				}
			}
			break;
		}
		case DBField.SaveType.Short:
		{
			short[] vals = (short[])val;
			if (vals != null)
			{
				for (int i = 0; i < vals.Length; i++)
				{
					valStr.AppendFormat(format, vals[i].ToString(SaveLocalization.SAVED_CULTURE));
				}
			}
			break;
		}
		}
		if (valStr.Length != 0)
		{
			valStr.Remove(valStr.Length - 1, 1);
			return valStr.ToString();
		}
		return null;
	}
}
