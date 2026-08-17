namespace Persistence.DataObj.Xml
{
	public class XmlSTTrend : XmlTestBased
	{
		public XmlSTTrend()
		{
			_xmlTag = "STTrend";
			_typename = "Persistence.DataObj.STTrend";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField item = new DBField("ValData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item);
			DBField item2 = new DBField("SlopeData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item2);
			DBField item3 = new DBField("StdData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item3);
			DBField item4 = new DBField("TWave", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Short, 128);
			_parameters.Add(item4);
			DBField item5 = new DBField("NumOfSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item5);
			DBField item6 = new DBField("JMeasure", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item6);
		}
	}
}
