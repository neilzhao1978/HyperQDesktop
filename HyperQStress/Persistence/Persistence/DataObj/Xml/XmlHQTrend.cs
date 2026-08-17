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
			DBField item = new DBField("ValData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item);
			DBField item2 = new DBField("NoiseLevelData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item2);
			DBField item3 = new DBField("NumOfSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item3);
			DBField item4 = new DBField("MapDataI", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item4);
			DBField item5 = new DBField("MapDataII", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item5);
			DBField item6 = new DBField("MapDataIII", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item6);
			DBField item7 = new DBField("MapDataaVR", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item7);
			DBField item8 = new DBField("MapDataaVL", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item8);
			DBField item9 = new DBField("MapDataaVF", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item9);
			DBField item10 = new DBField("MapDataV1", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item10);
			DBField item11 = new DBField("MapDataV2", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item11);
			DBField item12 = new DBField("MapDataV3", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item12);
			DBField item13 = new DBField("MapDataV4", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item13);
			DBField item14 = new DBField("MapDataV5", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item14);
			DBField item15 = new DBField("MapDataV6", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item15);
			DBField item16 = new DBField("MapDataNumSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(item16);
		}
	}
}
