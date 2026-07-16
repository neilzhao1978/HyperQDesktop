namespace Persistence.DataObj.Xml;

public class XmlEngineConfig : XmlDataObject
{
	public XmlEngineConfig()
	{
		_xmlTag = "EngineConfig";
		_typename = "Persistence.DataObj.EngineConfig";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("ConfigID", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field0);
		DBField field1 = new DBField("OptionName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
		_parameters.Add(field1);
		DBField field2 = new DBField("OptionValue", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field2);
	}
}
