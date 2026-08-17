using System;

namespace Persistence.DataObj
{
	public class BPTrend : TestBased
	{
		public static string FIELD_SYSTOLIC = "Systolic";

		public static string FIELD_DIASTOLIC = "Diastolic";

		public static string FIELD_TIMESTAMP = "Timestamp";

		private int _systolic;

		private int _diastolic;

		private int _timestamp;

		public int Systolic
		{
			get
			{
				return _systolic;
			}
			set
			{
				_systolic = value;
			}
		}

		public int Diastolic
		{
			get
			{
				return _diastolic;
			}
			set
			{
				_diastolic = value;
			}
		}

		public int Timestamp
		{
			get
			{
				return _timestamp;
			}
			set
			{
				_timestamp = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new BPTrend();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Systolic");
			_keys.Add("Diastolic");
			_keys.Add("Timestamp");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Systolic"] = _systolic;
			_values["Diastolic"] = _diastolic;
			_values["Timestamp"] = _timestamp;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["Systolic"];
			if (obj != DBNull.Value)
			{
				_systolic = (int)obj;
			}
			object obj2 = _values["Diastolic"];
			if (obj2 != DBNull.Value)
			{
				_diastolic = (int)obj2;
			}
			object obj3 = _values["Timestamp"];
			if (obj3 != DBNull.Value)
			{
				_timestamp = (int)obj3;
			}
		}
	}
}
