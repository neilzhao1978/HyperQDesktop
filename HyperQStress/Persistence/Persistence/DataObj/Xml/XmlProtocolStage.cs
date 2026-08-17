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
			DBField item = new DBField("ProtocolID", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 36);
			_parameters.Add(item);
			DBField item2 = new DBField("StageType", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item2);
			DBField item3 = new DBField("Number", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item3);
			DBField item4 = new DBField("Speed", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item4);
			DBField item5 = new DBField("Grade", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item5);
			DBField item6 = new DBField("Duration", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
			_parameters.Add(item6);
			DBField item7 = new DBField("BPMeasure", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
			_parameters.Add(item7);
			DBField item8 = new DBField("BPRepeat", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
			_parameters.Add(item8);
			DBField item9 = new DBField("PrintFirst", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
			_parameters.Add(item9);
			DBField item10 = new DBField("PrintRepeat", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 16);
			_parameters.Add(item10);
		}
	}
}
