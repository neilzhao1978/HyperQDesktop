using System;

namespace Persistence.DataObj
{
	public class EngineConfig : BaseDataObject
	{
		public static string FIELD_CONFIGID = "ConfigID";

		public static string FIELD_OPTIONNAME = "OptionName";

		public static string FIELD_OPTIONVALUE = "OptionValue";

		private int _configID;

		private string _optionName;

		private float _optionValue;

		public int ConfigID
		{
			get
			{
				return _configID;
			}
			set
			{
				_configID = value;
			}
		}

		public string OptionName
		{
			get
			{
				return _optionName;
			}
			set
			{
				_optionName = value;
			}
		}

		public float OptionValue
		{
			get
			{
				return _optionValue;
			}
			set
			{
				_optionValue = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new EngineConfig();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("ConfigID");
			_keys.Add("OptionName");
			_keys.Add("OptionValue");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["ConfigID"] = _configID;
			_values["OptionName"] = _optionName;
			_values["OptionValue"] = _optionValue;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["ConfigID"];
			if (obj != DBNull.Value)
			{
				_configID = (int)obj;
			}
			object obj2 = _values["OptionName"];
			if (obj2 != DBNull.Value)
			{
				_optionName = (string)obj2;
			}
			object obj3 = _values["OptionValue"];
			if (obj3 != DBNull.Value)
			{
				_optionValue = (float)obj3;
			}
		}
	}
}
