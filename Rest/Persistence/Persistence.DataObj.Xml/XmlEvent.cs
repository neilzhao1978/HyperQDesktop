namespace Persistence.DataObj.Xml;

public class XmlEvent : XmlDataObject
{
	public XmlEvent()
	{
		_xmlTag = "Event";
		_typename = "Persistence.DataObj.Event";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("Type", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field0);
		DBField field1 = new DBField("Description", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
		_parameters.Add(field1);
	}
}
