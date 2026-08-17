namespace Persistence.DataObj.Xml
{
	public class XmlStageEvent : XmlTestBased
	{
		public XmlStageEvent()
		{
			_xmlTag = "StageEvent";
			_typename = "Persistence.DataObj.StageEvent";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField startTimeField = new DBField("StartTime", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(startTimeField);
			DBField endTimeField = new DBField("EndTime", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(endTimeField);
			DBField totalStageTimeField = new DBField("TotalStageTime", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(totalStageTimeField);
			DBField stageTypeField = new DBField("StageType", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(stageTypeField);
			DBField speedField = new DBField("Speed", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(speedField);
			DBField gradeField = new DBField("Grade", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(gradeField);
			DBField definedTimeField = new DBField("DefinedTime", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(definedTimeField);
			DBField isManualField = new DBField("IsManual", "BOOLEAN", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(isManualField);
			DBField stageNumField = new DBField("StageNum", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(stageNumField);
			DBField orderNumField = new DBField("OrderNum", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(orderNumField);
		}
	}
}
