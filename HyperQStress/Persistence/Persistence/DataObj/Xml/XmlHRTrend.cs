namespace Persistence.DataObj.Xml
{
	public class XmlHRTrend : XmlTestBased
	{
		public XmlHRTrend()
		{
			_xmlTag = "HRTrend";
			_typename = "Persistence.DataObj.HRTrend";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField item = new DBField("NumOfSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item);
			DBField item2 = new DBField("ValData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item2);
			DBField item3 = new DBField("NoisyData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item3);
		}
	}
}
