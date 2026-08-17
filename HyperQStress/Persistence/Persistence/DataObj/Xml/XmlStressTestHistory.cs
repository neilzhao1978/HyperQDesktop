namespace Persistence.DataObj.Xml
{
	public class XmlStressTestHistory : XmlDataObject
	{
		public XmlStressTestHistory()
		{
			_xmlTag = "StressTestHistory";
			_typename = "Persistence.DataObj.StressTestHistory";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField item = new DBField("Index", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item);
			DBField item2 = new DBField("AbsReduction", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item2);
			DBField item3 = new DBField("RelReduction", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(item3);
			DBField item4 = new DBField("MaxQRS", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item4);
			DBField item5 = new DBField("MinPosLeads", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item5);
			DBField item6 = new DBField("MinValidLeads", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item6);
			DBField item7 = new DBField("OnSet", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item7);
			DBField item8 = new DBField("OffSet", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item8);
			DBField item9 = new DBField("PowerLineFilter", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item9);
			DBField item10 = new DBField("RelReductionThr", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item10);
			DBField item11 = new DBField("AbsReductionThr", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item11);
		}
	}
}
