using System;

namespace Persistence.DataObj
{
	public class ExerciseEcg : TestBased
	{
		public static string PRE_EXERCISE_ECG = "preExerciseEcg";

		public static string INTRA_EXERCISE_ECG = "intraExerciseEcg";

		public static string POST_EXERCISE_ECG = "postExerciseEcg";

		private float[] _preExerciseEcg;

		private float[] _intraExerciseEcg;

		private float[] _postExerciseEcg;

		public float[] preExerciseEcg
		{
			get
			{
				return _preExerciseEcg;
			}
			set
			{
				_preExerciseEcg = value;
			}
		}

		public float[] intraExerciseEcg
		{
			get
			{
				return _intraExerciseEcg;
			}
			set
			{
				_intraExerciseEcg = value;
			}
		}

		public float[] postExerciseEcg
		{
			get
			{
				return _postExerciseEcg;
			}
			set
			{
				_postExerciseEcg = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new ExerciseEcg();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("preExerciseEcg");
			_keys.Add("intraExerciseEcg");
			_keys.Add("postExerciseEcg");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["preExerciseEcg"] = _preExerciseEcg;
			_values["intraExerciseEcg"] = _intraExerciseEcg;
			_values["postExerciseEcg"] = _postExerciseEcg;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["preExerciseEcg"];
			if (obj != DBNull.Value)
			{
				_preExerciseEcg = (float[])obj;
			}
			object obj2 = _values["intraExerciseEcg"];
			if (obj2 != DBNull.Value)
			{
				_intraExerciseEcg = (float[])obj2;
			}
			object obj3 = _values["postExerciseEcg"];
			if (obj3 != DBNull.Value)
			{
				_postExerciseEcg = (float[])obj3;
			}
		}
	}
}
