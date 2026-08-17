using System;

namespace Persistence.DataObj
{
	public class LeadResult : BaseDataObject
	{
		public static string FIELD_NAME = "Name";

		public static string FIELD_SIGNAL_QUALITY = "SignalQuality";

		public static string FIELD_AB_DECREASE = "AbsoluteDecrease";

		public static string FIELD_REL_DECREASE = "RelDecrease";

		private string _Name;

		private float _signalQuality;

		private float _absDecrease;

		private float _relDecrease;

		public string Name
		{
			get
			{
				return _Name;
			}
			set
			{
				_Name = value;
			}
		}

		public float SignalQuality
		{
			get
			{
				return _signalQuality;
			}
			set
			{
				_signalQuality = value;
			}
		}

		public float AbsoluteDecrease
		{
			get
			{
				return _absDecrease;
			}
			set
			{
				_absDecrease = value;
			}
		}

		public float RelativeDecrease
		{
			get
			{
				return _relDecrease;
			}
			set
			{
				_relDecrease = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new LeadResult();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Name");
			_keys.Add("SignalQuality");
			_keys.Add("AbsDecrease");
			_keys.Add("RelDecrease");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Name"] = _Name;
			_values["SignalQuality"] = _signalQuality;
			_values["AbsDecrease"] = _absDecrease;
			_values["RelDecrease"] = _relDecrease;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["Name"];
			if (obj != DBNull.Value)
			{
				_Name = (string)obj;
			}
			object obj2 = _values["SignalQuality"];
			if (obj2 != DBNull.Value)
			{
				_signalQuality = (float)obj2;
			}
			object obj3 = _values["AbsDecrease"];
			if (obj3 != DBNull.Value)
			{
				_absDecrease = (float)obj3;
			}
			object obj4 = _values["RelDecrease"];
			if (obj4 != DBNull.Value)
			{
				_relDecrease = (float)obj4;
			}
		}
	}
}
