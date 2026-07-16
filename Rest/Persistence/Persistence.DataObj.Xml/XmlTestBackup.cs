namespace Persistence.DataObj.Xml;

public class XmlTestBackup : XmlDataObject
{
	public XmlTestBackup()
	{
		_xmlTag = "TestBackup";
		_typename = "Persistence.DataObj.TestBackup";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("TestId", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
		_parameters.Add(field0);
		DBField field1 = new DBField("BackupTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field1);
	}
}
