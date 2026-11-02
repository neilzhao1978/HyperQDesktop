namespace Persistence.DataObj.Xml;

public class XmlBPTrend : XmlTestBased
{
	public XmlBPTrend()
	{
		_xmlTag = "BPTrend";
		_typename = "Persistence.DataObj.BPTrend";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("Systolic", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field0);
		DBField field1 = new DBField("Diastolic", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field1);
		DBField field2 = new DBField("Timestamp", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field2);
	}
}
