namespace Persistence.DataObj.DB
{
	public class DBSTTrend : DBTestBased
	{
		public DBSTTrend()
		{
			_tableName = "STTrend";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField valDataField = new DBField("ValData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(valDataField);
			DBField slopeDataField = new DBField("SlopeData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(slopeDataField);
			DBField stdDataField = new DBField("StdData", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(stdDataField);
			DBField tWaveField = new DBField("TWave", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Short, 128);
			_parameters.Add(tWaveField);
			DBField numOfSamplesField = new DBField("NumOfSamples", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(numOfSamplesField);
			DBField jMeasureField = new DBField("JMeasure", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(jMeasureField);
		}
	}
}
