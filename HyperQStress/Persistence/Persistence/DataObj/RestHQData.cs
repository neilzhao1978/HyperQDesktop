using System;

namespace Persistence.DataObj
{
	public class RestHQData : TestBased
	{
		public static string FIELD_ECGHFDATA = "ECGHFData";

		public static string FIELD_ENVELOPEDATA = "EnvelopeData";

		public static string FIELD_RAZDATA = "RAZData";

		public static string FIELD_NUMOFSAMPLES = "NumOfSamples";

		public static string FIELD_ICMIRELDATA = "ICMIRelData";

		public static string FIELD_ICMIABSDATA = "ICMIAbsData";

		public static string FIELD_ICMINOISEDATA = "ICMINoiseData";

		public static string FIELD_ICMIMINNOISEINDX = "ICMIMinNoiseIndx";

		public static string FIELD_ICMICLASSTYPE = "ICMIClassType";

		public static string FIELD_ICMIDIAGCODE = "ICMIDiagCode";

		private float[] _eCGHFData;

		private float[] _envelopeData;

		private float[] _rAZData;

		private int _numOfSamples;

		private float[] _iCMIRelData;

		private float[] _iCMIAbsData;

		private float[] _iCMINoiseData;

		private int[] _iCMIMinNoiseIndx;

		private int[] _iCMIClassType;

		private int _iCMIDiagCode;

		public float[] ECGHFData
		{
			get
			{
				return _eCGHFData;
			}
			set
			{
				_eCGHFData = value;
			}
		}

		public float[] EnvelopeData
		{
			get
			{
				return _envelopeData;
			}
			set
			{
				_envelopeData = value;
			}
		}

		public float[] RAZData
		{
			get
			{
				return _rAZData;
			}
			set
			{
				_rAZData = value;
			}
		}

		public int NumOfSamples
		{
			get
			{
				return _numOfSamples;
			}
			set
			{
				_numOfSamples = value;
			}
		}

		public float[] ICMIRelData
		{
			get
			{
				return _iCMIRelData;
			}
			set
			{
				_iCMIRelData = value;
			}
		}

		public float[] ICMIAbsData
		{
			get
			{
				return _iCMIAbsData;
			}
			set
			{
				_iCMIAbsData = value;
			}
		}

		public float[] ICMINoiseData
		{
			get
			{
				return _iCMINoiseData;
			}
			set
			{
				_iCMINoiseData = value;
			}
		}

		public int[] ICMIMinNoiseIndx
		{
			get
			{
				return _iCMIMinNoiseIndx;
			}
			set
			{
				_iCMIMinNoiseIndx = value;
			}
		}

		public int[] ICMIClassType
		{
			get
			{
				return _iCMIClassType;
			}
			set
			{
				_iCMIClassType = value;
			}
		}

		public int ICMIDiagCode
		{
			get
			{
				return _iCMIDiagCode;
			}
			set
			{
				_iCMIDiagCode = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new RestHQData();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("ECGHFData");
			_keys.Add("EnvelopeData");
			_keys.Add("RAZData");
			_keys.Add("NumOfSamples");
			_keys.Add("ICMIRelData");
			_keys.Add("ICMIAbsData");
			_keys.Add("ICMINoiseData");
			_keys.Add("ICMIMinNoiseIndx");
			_keys.Add("ICMIClassType");
			_keys.Add("ICMIDiagCode");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["ECGHFData"] = _eCGHFData;
			_values["EnvelopeData"] = _envelopeData;
			_values["RAZData"] = _rAZData;
			_values["NumOfSamples"] = _numOfSamples;
			_values["ICMIRelData"] = _iCMIRelData;
			_values["ICMIAbsData"] = _iCMIAbsData;
			_values["ICMINoiseData"] = _iCMINoiseData;
			_values["ICMIMinNoiseIndx"] = _iCMIMinNoiseIndx;
			_values["ICMIClassType"] = _iCMIClassType;
			_values["ICMIDiagCode"] = _iCMIDiagCode;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["ECGHFData"];
			if (obj != DBNull.Value)
			{
				_eCGHFData = (float[])obj;
			}
			object obj2 = _values["EnvelopeData"];
			if (obj2 != DBNull.Value)
			{
				_envelopeData = (float[])obj2;
			}
			object obj3 = _values["RAZData"];
			if (obj3 != DBNull.Value)
			{
				_rAZData = (float[])obj3;
			}
			object obj4 = _values["NumOfSamples"];
			if (obj4 != DBNull.Value)
			{
				_numOfSamples = (int)obj4;
			}
			object obj5 = _values["ICMIRelData"];
			if (obj5 != DBNull.Value)
			{
				_iCMIRelData = (float[])obj5;
			}
			object obj6 = _values["ICMIAbsData"];
			if (obj6 != DBNull.Value)
			{
				_iCMIAbsData = (float[])obj6;
			}
			object obj7 = _values["ICMINoiseData"];
			if (obj7 != DBNull.Value)
			{
				_iCMINoiseData = (float[])obj7;
			}
			object obj8 = _values["ICMIMinNoiseIndx"];
			if (obj8 != DBNull.Value)
			{
				_iCMIMinNoiseIndx = (int[])obj8;
			}
			object obj9 = _values["ICMIClassType"];
			if (obj9 != DBNull.Value)
			{
				_iCMIClassType = (int[])obj9;
			}
			object obj10 = _values["ICMIDiagCode"];
			if (obj10 != DBNull.Value)
			{
				_iCMIDiagCode = (int)obj10;
			}
		}
	}
}
