namespace Persistence.DataObj.Xml;

public class XmlOptionItem : XmlDataObject
{
	public XmlOptionItem()
	{
		_xmlTag = "OptionItem";
		_typename = "Persistence.DataObj.OptionItem";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("Category", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 32);
		_parameters.Add(field0);
		DBField field1 = new DBField("Name", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 64);
		_parameters.Add(field1);
		DBField field2 = new DBField("Display", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
		_parameters.Add(field2);
		DBField field3 = new DBField("Type", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 32);
		_parameters.Add(field3);
		DBField field4 = new DBField("Value", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
		_parameters.Add(field4);
		DBField field5 = new DBField("DefValue", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
		_parameters.Add(field5);
		DBField field6 = new DBField("Validation", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 256);
		_parameters.Add(field6);
		DBField field7 = new DBField("Dependencies", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
		_parameters.Add(field7);
	}
}
