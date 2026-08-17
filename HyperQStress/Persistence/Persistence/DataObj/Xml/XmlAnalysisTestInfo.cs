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
			DBField protocolField = new DBField("Protocol", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(protocolField);
			DBField startTimeField = new DBField("StartTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(startTimeField);
			DBField endTimeField = new DBField("EndTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(endTimeField);
			DBField startStressField = new DBField("StartStress", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(startStressField);
			DBField startRecoveryField = new DBField("StartRecovery", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(startRecoveryField);
			DBField qrsPos1Field = new DBField("QRSPos1", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(qrsPos1Field);
			DBField qrsPos2Field = new DBField("QRSPos2", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(qrsPos2Field);
			DBField testTypeField = new DBField("TestType", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(testTypeField);
		}
	}
}
