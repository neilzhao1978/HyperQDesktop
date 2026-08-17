namespace Persistence.DataObj.Xml
{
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
			DBField testIdField = new DBField("TestId", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(testIdField);
			DBField backupTimeField = new DBField("BackupTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(backupTimeField);
		}
	}
}
