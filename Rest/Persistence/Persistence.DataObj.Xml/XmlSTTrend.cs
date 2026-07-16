namespace Persistence.DataObj.Xml;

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
		DBField field0 = new DBField("ValData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field0);
		DBField field1 = new DBField("SlopeData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field1);
		DBField field2 = new DBField("StdData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field2);
		DBField field3 = new DBField("TWave", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Short, 128);
		_parameters.Add(field3);
		DBField field4 = new DBField("NumOfSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field4);
		DBField field5 = new DBField("JMeasure", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field5);
	}
}
