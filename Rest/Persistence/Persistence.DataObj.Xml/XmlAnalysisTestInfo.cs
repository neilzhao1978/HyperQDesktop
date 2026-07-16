namespace Persistence.DataObj.Xml;

public class XmlAnalysisTestInfo : XmlDataObject
{
	public XmlAnalysisTestInfo()
	{
		_xmlTag = "AnalysisTestInfo";
		_typename = "Persistence.DataObj.AnalysisTestInfo";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("Protocol", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
		_parameters.Add(field0);
		DBField field1 = new DBField("StartTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field1);
		DBField field2 = new DBField("EndTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field2);
		DBField field3 = new DBField("StartStress", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field3);
		DBField field4 = new DBField("StartRecovery", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field4);
		DBField field5 = new DBField("QRSPos1", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field5);
		DBField field6 = new DBField("QRSPos2", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field6);
		DBField field7 = new DBField("TestType", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
		_parameters.Add(field7);
	}
}
