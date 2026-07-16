namespace Persistence.DataObj.Xml;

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
		DBField field0 = new DBField("NumOfSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field0);
		DBField field1 = new DBField("ValData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field1);
		DBField field2 = new DBField("NoisyData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field2);
	}
}
