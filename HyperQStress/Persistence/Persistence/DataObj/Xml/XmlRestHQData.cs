namespace Persistence.DataObj.Xml
{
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
			DBField ecghfDataField = new DBField("ECGHFData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(ecghfDataField);
			DBField envelopeDataField = new DBField("EnvelopeData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(envelopeDataField);
			DBField razDataField = new DBField("RAZData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(razDataField);
			DBField numOfSamplesField = new DBField("NumOfSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(numOfSamplesField);
			DBField icmiRelDataField = new DBField("ICMIRelData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(icmiRelDataField);
			DBField icmiAbsDataField = new DBField("ICMIAbsData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(icmiAbsDataField);
			DBField icmiNoiseDataField = new DBField("ICMINoiseData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(icmiNoiseDataField);
			DBField icmiMinNoiseIndxField = new DBField("ICMIMinNoiseIndx", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Int, 128);
			_parameters.Add(icmiMinNoiseIndxField);
			DBField icmiClassTypeField = new DBField("ICMIClassType", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Int, 128);
			_parameters.Add(icmiClassTypeField);
			DBField icmiDiagCodeField = new DBField("ICMIDiagCode", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(icmiDiagCodeField);
		}
	}
}
