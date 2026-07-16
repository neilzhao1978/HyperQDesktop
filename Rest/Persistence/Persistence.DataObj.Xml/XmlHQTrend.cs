namespace Persistence.DataObj.Xml;

public class XmlHQTrend : XmlTestBased
{
	public XmlHQTrend()
	{
		_xmlTag = "HQTrend";
		_typename = "Persistence.DataObj.HQTrend";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("ValData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field0);
		DBField field1 = new DBField("NoiseLevelData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field1);
		DBField field8 = new DBField("NumOfSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field8);
		DBField field9 = new DBField("MapDataI", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field9);
		DBField field10 = new DBField("MapDataII", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field10);
		DBField field11 = new DBField("MapDataIII", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field11);
		DBField field12 = new DBField("MapDataaVR", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field12);
		DBField field13 = new DBField("MapDataaVL", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field13);
		DBField field14 = new DBField("MapDataaVF", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field14);
		DBField field15 = new DBField("MapDataV1", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field15);
		DBField field2 = new DBField("MapDataV2", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field2);
		DBField field3 = new DBField("MapDataV3", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field3);
		DBField field4 = new DBField("MapDataV4", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field4);
		DBField field5 = new DBField("MapDataV5", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field5);
		DBField field6 = new DBField("MapDataV6", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field6);
		DBField field7 = new DBField("MapDataNumSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field7);
	}
}
