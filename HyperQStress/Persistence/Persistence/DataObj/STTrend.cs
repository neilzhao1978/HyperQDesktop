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
			object obj = _values["ValData"];
			if (obj != DBNull.Value)
			{
				_valData = (float[])obj;
			}
			object obj2 = _values["SlopeData"];
			if (obj2 != DBNull.Value)
			{
				_slopeData = (float[])obj2;
			}
			object obj3 = _values["StdData"];
			if (obj3 != DBNull.Value)
			{
				_stdData = (float[])obj3;
			}
			object obj4 = _values["TWave"];
			if (obj4 != DBNull.Value)
			{
				_tWave = (short[])obj4;
			}
			object obj5 = _values["NumOfSamples"];
			if (obj5 != DBNull.Value)
			{
				_numOfSamples = (int)obj5;
			}
			object obj6 = _values["JMeasure"];
			if (obj6 != DBNull.Value)
			{
				_jMeasure = (int)obj6;
			}
		}
	}
}
