namespace Persistence.DataObj.Xml
{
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
			DBField item = new DBField("TechID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(item);
			DBField item2 = new DBField("PhysicianID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(item2);
			DBField item3 = new DBField("ProtocolID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(item3);
			DBField item4 = new DBField("PatientID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(item4);
			DBField item5 = new DBField("Reason", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(item5);
			DBField item6 = new DBField("Medications", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(item6);
			DBField item7 = new DBField("ReasonForEnding", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(item7);
			DBField item8 = new DBField("Interpretation", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 2048);
			_parameters.Add(item8);
			DBField item9 = new DBField("StartTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item9);
			DBField item10 = new DBField("EndTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item10);
			DBField item11 = new DBField("SoftwareVersion", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
			_parameters.Add(item11);
			DBField item12 = new DBField("DAQDeviceType", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item12);
			DBField item13 = new DBField("DirtyFlag", "BOOLEAN", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item13);
			DBField item14 = new DBField("EngineConfigID", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item14);
			DBField item15 = new DBField("SiteID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(item15);
			DBField item16 = new DBField("MaxHR", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item16);
			DBField item17 = new DBField("TargetHRPercent", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item17);
		}
	}
}
