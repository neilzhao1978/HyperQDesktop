namespace HyperQAnalysis
{
	internal class Constants
	{
		public class DataFiles
		{
			public const string SCHILLER_FILE_EXTENSION = ".ful";
			public const int MaximumFileLengthInMinutes = 60;
		}

		public class OpenTest
		{
			public const int SearchBoxMaxLength = 35;
		}

		public class Settings
		{
			public const int PasswordMaxLength = 10;
			public const int LoginPasswordMaxLength = 20;
			public const int LoginPasswordMinLength = 8;
			public const float RelativeReductionMin = 1f;
			public const float RelativeReductionMax = 100f;
			public const float AbsoluteReductionMin = 0f;
			public const float AbsoluteReductionMax = 9.999999f;
		}

		public class PatientInfo
		{
			public const int PatientNameMaxLength = 35;
		}
	}
}
