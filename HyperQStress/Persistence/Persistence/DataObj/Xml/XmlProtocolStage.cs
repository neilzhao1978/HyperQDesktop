namespace Persistence.DataObj.Xml
{
	public class XmlProtocolStage : XmlDataObject
	{
		public XmlProtocolStage()
		{
			_xmlTag = "ProtocolStage";
			_typename = "Persistence.DataObj.ProtocolStage";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField protocolIDField = new DBField("ProtocolID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(protocolIDField);
			DBField stageTypeField = new DBField("StageType", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(stageTypeField);
			DBField numberField = new DBField("Number", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(numberField);
			DBField speedField = new DBField("Speed", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(speedField);
			DBField gradeField = new DBField("Grade", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(gradeField);
			DBField durationField = new DBField("Duration", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
			_parameters.Add(durationField);
			DBField bpMeasureField = new DBField("BPMeasure", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
			_parameters.Add(bpMeasureField);
			DBField bpRepeatField = new DBField("BPRepeat", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
			_parameters.Add(bpRepeatField);
			DBField printFirstField = new DBField("PrintFirst", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
			_parameters.Add(printFirstField);
			DBField printRepeatField = new DBField("PrintRepeat", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
			_parameters.Add(printRepeatField);
		}
	}
}
