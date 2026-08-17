namespace Persistence.DataObj.Xml
{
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
			DBField item = new DBField("TechID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(item);
			DBField item2 = new DBField("PhysicianID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(item2);
			DBField item3 = new DBField("PatientID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(item3);
			DBField item4 = new DBField("Reason", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(item4);
			DBField item5 = new DBField("Medications", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(item5);
			DBField item6 = new DBField("ReasonForEnding", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(item6);
			DBField item7 = new DBField("Interpretation", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 2048);
			_parameters.Add(item7);
			DBField item8 = new DBField("StartTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item8);
			DBField item9 = new DBField("EndTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item9);
			DBField item10 = new DBField("SoftwareVersion", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
			_parameters.Add(item10);
			DBField item11 = new DBField("DAQDeviceType", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item11);
			DBField item12 = new DBField("EngineConfigID", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item12);
			DBField item13 = new DBField("SiteID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(item13);
		}
	}
}
