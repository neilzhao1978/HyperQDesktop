namespace Persistence.DataObj.Xml;

public class XmlPredefinedText : XmlDataObject
{
	public XmlPredefinedText()
	{
		_xmlTag = "PredefinedText";
		_typename = "Persistence.DataObj.PredefinedText";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("Type", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
		_parameters.Add(field0);
		DBField field1 = new DBField("Severity", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field1);
		DBField field2 = new DBField("Text", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 512);
		_parameters.Add(field2);
		DBField field3 = new DBField("Display", "BOOLEAN", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field3);
	}
}
