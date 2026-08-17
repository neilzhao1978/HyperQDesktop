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
			DBField indexField = new DBField("Index", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(indexField);
			DBField absReductionField = new DBField("AbsReduction", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(absReductionField);
			DBField relReductionField = new DBField("RelReduction", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(relReductionField);
			DBField maxQRSField = new DBField("MaxQRS", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(maxQRSField);
			DBField minPosLeadsField = new DBField("MinPosLeads", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(minPosLeadsField);
			DBField minValidLeadsField = new DBField("MinValidLeads", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(minValidLeadsField);
			DBField onSetField = new DBField("OnSet", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(onSetField);
			DBField offSetField = new DBField("OffSet", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(offSetField);
			DBField powerLineFilterField = new DBField("PowerLineFilter", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(powerLineFilterField);
			DBField relReductionThrField = new DBField("RelReductionThr", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(relReductionThrField);
			DBField absReductionThrField = new DBField("AbsReductionThr", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(absReductionThrField);
		}
	}
}
