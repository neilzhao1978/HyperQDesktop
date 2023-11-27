namespace HyperQAnalysis
{
    using System;

     class Constants
    {
        public class DataFiles
        {
            public const string SCHILLER_FILE_EXTENSION = ".ful";
            public const int MaximumFileLengthInMinutes = 60;
        }

        public class OpenTest
        {
            public const int SearchBoxMaxLength = 0x23;
        }

        public class PatientCSV
        {
            public const string FILENAME = "Patients.csv";
            public const int ECG_FILENAME_INDEX = 5;
            public const int INFO_FILENAME_INDEX = 4;
        }

        public class PatientInfo
        {
            public const int PatientNameMaxLength = 0x23;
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
    }
}

