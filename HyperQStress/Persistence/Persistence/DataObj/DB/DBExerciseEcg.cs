namespace Persistence.DataObj.DB
{
	internal class DBExerciseEcg : DBTestBased
	{
		public DBExerciseEcg()
		{
			_tableName = "ExerciseEcg";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField item = new DBField("preExerciseEcg", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item);
			new DBField("intraExerciseEcg", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item);
			new DBField("postExerciseEcg", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 128);
			_parameters.Add(item);
		}
	}
}
