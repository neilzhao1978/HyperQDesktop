namespace Persistence.DataObj.Xml;

public class XmlFetalECGData : XmlTestBased
{
	public XmlFetalECGData()
	{
		_xmlTag = "FetalECGData";
		_typename = "Persistence.DataObj.FetalECGData";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("Data", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field0);
		DBField field1 = new DBField("Segment", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field1);
		DBField field2 = new DBField("StartTime", "INTEGER", isReference: false, indexKey: true, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field2);
		DBField field3 = new DBField("EndTime", "INTEGER", isReference: false, indexKey: true, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field3);
		DBField field4 = new DBField("NumOfSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field4);
	}
}
