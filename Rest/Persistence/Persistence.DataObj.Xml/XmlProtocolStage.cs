namespace Persistence.DataObj.Xml;

public class XmlProtocolStage : XmlDataObject
{
	public XmlProtocolStage()
	{
		_xmlTag = "ProtocolStage";
		_typename = "Persistence.DataObj.ProtocolStage";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("ProtocolID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
		_parameters.Add(field0);
		DBField field1 = new DBField("StageType", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field1);
		DBField field2 = new DBField("Number", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field2);
		DBField field3 = new DBField("Speed", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field3);
		DBField field4 = new DBField("Grade", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field4);
		DBField field5 = new DBField("Duration", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
		_parameters.Add(field5);
		DBField field6 = new DBField("BPMeasure", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
		_parameters.Add(field6);
		DBField field7 = new DBField("BPRepeat", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
		_parameters.Add(field7);
		DBField field8 = new DBField("PrintFirst", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
		_parameters.Add(field8);
		DBField field9 = new DBField("PrintRepeat", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
		_parameters.Add(field9);
	}
}
