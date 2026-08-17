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
			DBField numOfSamplesField = new DBField("NumOfSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(numOfSamplesField);
			DBField valDataField = new DBField("ValData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(valDataField);
			DBField noisyDataField = new DBField("NoisyData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(noisyDataField);
		}
	}
}
