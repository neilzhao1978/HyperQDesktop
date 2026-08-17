namespace Persistence.DataObj.DB
{
	public class DBUsrEventType : DBDataObject
	{
		public DBUsrEventType()
		{
			_tableName = "UsrEventType";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField typeField = new DBField("Type", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 64);
			_parameters.Add(typeField);
			DBField descriptionField = new DBField("Description", "String", isReference: false, indexKey: false, primaryKey: false, append: false, DBField.SaveType.None, 128);
			_parameters.Add(descriptionField);
		}
	}
}
