namespace Persistence.DataObj.DB
{
	public class DBEngineConfig : DBDataObject
	{
		public DBEngineConfig()
		{
			_tableName = "EngineConfig";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField configIDField = new DBField("ConfigID", "INTEGER", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(configIDField);
			DBField optionNameField = new DBField("OptionName", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(optionNameField);
			DBField optionValueField = new DBField("OptionValue", "FLOAT", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None);
			_parameters.Add(optionValueField);
		}
	}
}
