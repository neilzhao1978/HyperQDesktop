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
			DBField preExerciseEcgField = new DBField("preExerciseEcg", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 500);
			_parameters.Add(preExerciseEcgField);
			DBField intraExerciseEcgField = new DBField("intraExerciseEcg", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 500);
			_parameters.Add(intraExerciseEcgField);
			DBField postExerciseEcgField = new DBField("postExerciseEcg", "String", isReference: true, indexKey: false, primaryKey: false, append: false, DBField.SaveType.Float, 500);
			_parameters.Add(postExerciseEcgField);
		}
	}
}
