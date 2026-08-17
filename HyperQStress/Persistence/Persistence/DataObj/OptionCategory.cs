using System;

namespace Persistence.DataObj
{
	public class OptionCategory : BaseDataObject
	{
		public static string FIELD_NAME = "Name";

		private string _name;

		public string Name
		{
			get
			{
				return _name;
			}
			set
			{
				_name = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new OptionCategory();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Name");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Name"] = _name;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["Name"];
			if (obj != DBNull.Value)
			{
				_name = (string)obj;
			}
		}
	}
}
