namespace Persistence.DataObj.Xml;

public class XmlRestInfo : XmlDataObject
{
	public XmlRestInfo()
	{
		_xmlTag = "RestInfo";
		_typename = "Persistence.DataObj.RestInfo";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("TechID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
		_parameters.Add(field0);
		DBField field1 = new DBField("PhysicianID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
		_parameters.Add(field1);
		DBField field5 = new DBField("PatientID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
		_parameters.Add(field5);
		DBField field6 = new DBField("Reason", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
		_parameters.Add(field6);
		DBField field7 = new DBField("Medications", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
		_parameters.Add(field7);
		DBField field8 = new DBField("ReasonForEnding", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
		_parameters.Add(field8);
		DBField field9 = new DBField("Interpretation", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 2048);
		_parameters.Add(field9);
		DBField field10 = new DBField("StartTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field10);
		DBField field11 = new DBField("EndTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field11);
		DBField field12 = new DBField("SoftwareVersion", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
		_parameters.Add(field12);
		DBField field2 = new DBField("DAQDeviceType", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field2);
		DBField field3 = new DBField("EngineConfigID", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field3);
		DBField field4 = new DBField("SiteID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
		_parameters.Add(field4);
	}
}
