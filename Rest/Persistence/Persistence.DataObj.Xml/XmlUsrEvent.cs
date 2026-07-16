namespace Persistence.DataObj.Xml;

public class XmlUsrEvent : XmlTestBased
{
	public XmlUsrEvent()
	{
		_xmlTag = "UsrEvent";
		_typename = "Persistence.DataObj.UsrEvent";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("Timestamp", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field0);
		DBField field1 = new DBField("Type", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
		_parameters.Add(field1);
		DBField field2 = new DBField("Severity", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field2);
		DBField field3 = new DBField("Text", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
		_parameters.Add(field3);
	}
}
