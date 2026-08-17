using System;

namespace Persistence.DataObj
{
	public class STTrend : TestBased
	{
		public static string FIELD_VALDATA = "ValData";
		public static string FIELD_SLOPEDATA = "SlopeData";
		public static string FIELD_STDDATA = "StdData";
		public static string FIELD_TWAVE = "TWave";
		public static string FIELD_NUMOFSAMPLES = "NumOfSamples";
		public static string FIELD_JMEASURE = "JMeasure";
		private float[] _valData;
		private float[] _slopeData;
		private float[] _stdData;
		private short[] _tWave;
		private int _numOfSamples;
		private int _jMeasure;

		public float[] ValData
		{
			get
			{
				return _valData;
			}
			set
			{
				_valData = value;
			}
		}

		public float[] SlopeData
		{
			get
			{
				return _slopeData;
			}
			set
			{
				_slopeData = value;
			}
		}

		public float[] StdData
		{
			get
			{
				return _stdData;
			}
			set
			{
				_stdData = value;
			}
		}

		public short[] TWave
		{
			get
			{
				return _tWave;
			}
			set
			{
				_tWave = value;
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

		public int JMeasure
		{
			get
			{
				return _jMeasure;
			}
			set
			{
				_jMeasure = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new STTrend();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("ValData");
			_keys.Add("SlopeData");
			_keys.Add("StdData");
			_keys.Add("TWave");
			_keys.Add("NumOfSamples");
			_keys.Add("JMeasure");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["ValData"] = _valData;
			_values["SlopeData"] = _slopeData;
			_values["StdData"] = _stdData;
			_values["TWave"] = _tWave;
			_values["NumOfSamples"] = _numOfSamples;
			_values["JMeasure"] = _jMeasure;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object valDataValue = _values["ValData"];
			if (valDataValue != DBNull.Value)
			{
				_valData = (float[])valDataValue;
			}
			object slopeDataValue = _values["SlopeData"];
			if (slopeDataValue != DBNull.Value)
			{
				_slopeData = (float[])slopeDataValue;
			}
			object stdDataValue = _values["StdData"];
			if (stdDataValue != DBNull.Value)
			{
				_stdData = (float[])stdDataValue;
			}
			object tWaveValue = _values["TWave"];
			if (tWaveValue != DBNull.Value)
			{
				_tWave = (short[])tWaveValue;
			}
			object numOfSamplesValue = _values["NumOfSamples"];
			if (numOfSamplesValue != DBNull.Value)
			{
				_numOfSamples = (int)numOfSamplesValue;
			}
			object jMeasureValue = _values["JMeasure"];
			if (jMeasureValue != DBNull.Value)
			{
				_jMeasure = (int)jMeasureValue;
			}
		}
	}
}
