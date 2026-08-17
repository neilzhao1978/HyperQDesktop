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
			DBField techIDField = new DBField("TechID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(techIDField);
			DBField physicianIDField = new DBField("PhysicianID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(physicianIDField);
			DBField protocolIDField = new DBField("ProtocolID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(protocolIDField);
			DBField patientIDField = new DBField("PatientID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(patientIDField);
			DBField reasonField = new DBField("Reason", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(reasonField);
			DBField medicationsField = new DBField("Medications", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(medicationsField);
			DBField reasonForEndingField = new DBField("ReasonForEnding", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 1024);
			_parameters.Add(reasonForEndingField);
			DBField interpretationField = new DBField("Interpretation", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 2048);
			_parameters.Add(interpretationField);
			DBField startTimeField = new DBField("StartTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(startTimeField);
			DBField endTimeField = new DBField("EndTime", "DATETIME", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(endTimeField);
			DBField softwareVersionField = new DBField("SoftwareVersion", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
			_parameters.Add(softwareVersionField);
			DBField daqDeviceTypeField = new DBField("DAQDeviceType", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(daqDeviceTypeField);
			DBField dirtyFlagField = new DBField("DirtyFlag", "BOOLEAN", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(dirtyFlagField);
			DBField engineConfigIDField = new DBField("EngineConfigID", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(engineConfigIDField);
			DBField siteIDField = new DBField("SiteID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(siteIDField);
			DBField maxHRField = new DBField("MaxHR", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(maxHRField);
			DBField targetHRPercentField = new DBField("TargetHRPercent", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(targetHRPercentField);
		}
	}
}
