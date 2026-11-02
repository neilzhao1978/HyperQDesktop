namespace Persistence.DataObj.Xml;

public class XmlRestHQData : XmlTestBased
{
	public XmlRestHQData()
	{
		_xmlTag = "RestHQData";
		_typename = "Persistence.DataObj.RestHQData";
	}

	protected override void UpdateParameters()
	{
		base.UpdateParameters();
		DBField field0 = new DBField("ECGHFData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field0);
		DBField field1 = new DBField("EnvelopeData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field1);
		DBField field2 = new DBField("RAZData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field2);
		DBField field3 = new DBField("NumOfSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field3);
		DBField field4 = new DBField("ICMIRelData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field4);
		DBField field5 = new DBField("ICMIAbsData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field5);
		DBField field6 = new DBField("ICMINoiseData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
		_parameters.Add(field6);
		DBField field7 = new DBField("ICMIMinNoiseIndx", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Int, 128);
		_parameters.Add(field7);
		DBField field8 = new DBField("ICMIClassType", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Int, 128);
		_parameters.Add(field8);
		DBField field9 = new DBField("ICMIDiagCode", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
		_parameters.Add(field9);
	}
}
