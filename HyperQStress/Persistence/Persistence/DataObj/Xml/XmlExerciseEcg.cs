namespace Persistence.DataObj.Xml
{
	internal class XmlExerciseEcg : XmlTestBased
	{
		public XmlExerciseEcg()
		{
			_xmlTag = "ExerciseEcg";
			_typename = "Persistence.DataObj.ExerciseEcg";
		}

		protected override void UpdateParameters()
		{
			base.UpdateParameters();
			DBField item = new DBField("preExerciseEcg", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 500);
			_parameters.Add(item);
			DBField item2 = new DBField("intraExerciseEcg", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 500);
			_parameters.Add(item2);
			DBField item3 = new DBField("postExerciseEcg", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 500);
			_parameters.Add(item3);
		}
	}
}
