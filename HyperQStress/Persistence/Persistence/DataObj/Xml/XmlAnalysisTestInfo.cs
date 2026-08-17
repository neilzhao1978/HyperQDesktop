namespace Persistence.DataObj.Xml
{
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
			DBField item = new DBField("Protocol", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(item);
			DBField item2 = new DBField("StartTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item2);
			DBField item3 = new DBField("EndTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item3);
			DBField item4 = new DBField("StartStress", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item4);
			DBField item5 = new DBField("StartRecovery", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item5);
			DBField item6 = new DBField("QRSPos1", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item6);
			DBField item7 = new DBField("QRSPos2", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item7);
			DBField item8 = new DBField("TestType", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(item8);
		}
	}
}
