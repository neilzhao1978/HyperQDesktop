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
			object nameValue = _values["Name"];
			if (nameValue != DBNull.Value)
			{
				_Name = (string)nameValue;
			}
			object signalQualityValue = _values["SignalQuality"];
			if (signalQualityValue != DBNull.Value)
			{
				_signalQuality = (float)signalQualityValue;
			}
			object absDecreaseValue = _values["AbsDecrease"];
			if (absDecreaseValue != DBNull.Value)
			{
				_absDecrease = (float)absDecreaseValue;
			}
			object relDecreaseValue = _values["RelDecrease"];
			if (relDecreaseValue != DBNull.Value)
			{
				_relDecrease = (float)relDecreaseValue;
			}
		}
	}
}
