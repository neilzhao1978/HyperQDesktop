namespace Persistence.DataObj.Xml
{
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
			DBField valDataField = new DBField("ValData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(valDataField);
			DBField noiseLevelDataField = new DBField("NoiseLevelData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(noiseLevelDataField);
			DBField numOfSamplesField = new DBField("NumOfSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(numOfSamplesField);
			DBField mapDataIField = new DBField("MapDataI", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(mapDataIField);
			DBField mapDataIIField = new DBField("MapDataII", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(mapDataIIField);
			DBField mapDataIIIField = new DBField("MapDataIII", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(mapDataIIIField);
			DBField mapDataaVRField = new DBField("MapDataaVR", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(mapDataaVRField);
			DBField mapDataaVLField = new DBField("MapDataaVL", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(mapDataaVLField);
			DBField mapDataaVFField = new DBField("MapDataaVF", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(mapDataaVFField);
			DBField mapDataV1Field = new DBField("MapDataV1", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(mapDataV1Field);
			DBField mapDataV2Field = new DBField("MapDataV2", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(mapDataV2Field);
			DBField mapDataV3Field = new DBField("MapDataV3", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(mapDataV3Field);
			DBField mapDataV4Field = new DBField("MapDataV4", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(mapDataV4Field);
			DBField mapDataV5Field = new DBField("MapDataV5", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(mapDataV5Field);
			DBField mapDataV6Field = new DBField("MapDataV6", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(mapDataV6Field);
			DBField mapDataNumSamplesField = new DBField("MapDataNumSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(mapDataNumSamplesField);
		}
	}
}
