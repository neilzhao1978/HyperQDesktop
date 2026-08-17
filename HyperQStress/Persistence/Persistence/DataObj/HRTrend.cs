using System;

namespace Persistence.DataObj
{
	public class HRTrend : TestBased
	{
		public static string FIELD_NUMOFSAMPLES = "NumOfSamples";
		public static string FIELD_VALDATA = "ValData";
		public static string FIELD_NOISYDATA = "NoisyData";
		private int _numOfSamples;
		private float[] _valData;
		private float[] _noisyData;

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

		public float[] NoisyData
		{
			get
			{
				return _noisyData;
			}
			set
			{
				_noisyData = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new HRTrend();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("NumOfSamples");
			_keys.Add("ValData");
			_keys.Add("NoisyData");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["NumOfSamples"] = _numOfSamples;
			_values["ValData"] = _valData;
			_values["NoisyData"] = _noisyData;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object numOfSamplesValue = _values["NumOfSamples"];
			if (numOfSamplesValue != DBNull.Value)
			{
				_numOfSamples = (int)numOfSamplesValue;
			}
			object valDataValue = _values["ValData"];
			if (valDataValue != DBNull.Value)
			{
				_valData = (float[])valDataValue;
			}
			object noisyDataValue = _values["NoisyData"];
			if (noisyDataValue != DBNull.Value)
			{
				_noisyData = (float[])noisyDataValue;
			}
		}
	}
}
