namespace Persistence.DataObj.Xml;

public class XmlTestInfo : XmlDataObject
{
	public XmlTestInfo()
	{
		_xmlTag = "TestInfo";
		_typename = "Persistence.DataObj.TestInfo";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("TechID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
		_parameters.Add(field0);
		DBField field1 = new DBField("PhysicianID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
		_parameters.Add(field1);
		DBField field9 = new DBField("ProtocolID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
		_parameters.Add(field9);
		DBField field10 = new DBField("PatientID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
		_parameters.Add(field10);
		DBField field11 = new DBField("Reason", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
		_parameters.Add(field11);
		DBField field12 = new DBField("Medications", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
		_parameters.Add(field12);
		DBField field13 = new DBField("ReasonForEnding", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
		_parameters.Add(field13);
		DBField field14 = new DBField("Interpretation", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 2048);
		_parameters.Add(field14);
		DBField field15 = new DBField("StartTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field15);
		DBField field16 = new DBField("EndTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field16);
		DBField field2 = new DBField("SoftwareVersion", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
		_parameters.Add(field2);
		DBField field3 = new DBField("DAQDeviceType", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field3);
		DBField field4 = new DBField("DirtyFlag", "BOOLEAN", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field4);
		DBField field5 = new DBField("EngineConfigID", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field5);
		DBField field6 = new DBField("SiteID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
		_parameters.Add(field6);
		DBField field7 = new DBField("MaxHR", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field7);
		DBField field8 = new DBField("TargetHRPercent", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field8);
	}
}
