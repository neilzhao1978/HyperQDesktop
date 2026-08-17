using System;

namespace Persistence.DataObj
{
	public class Event : BaseDataObject
	{
		public static string FIELD_TYPE = "Type";
		public static string FIELD_DESCRIPTION = "Description";
		private int _type;
		private string _description;

		public int Type
		{
			get
			{
				return _type;
			}
			set
			{
				_type = value;
			}
		}

		public string Description
		{
			get
			{
				return _description;
			}
			set
			{
				_description = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new Event();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Type");
			_keys.Add("Description");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Type"] = _type;
			_values["Description"] = _description;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object typeValue = _values["Type"];
			if (typeValue != DBNull.Value)
			{
				_type = (int)typeValue;
			}
			object descriptionValue = _values["Description"];
			if (descriptionValue != DBNull.Value)
			{
				_description = (string)descriptionValue;
			}
		}
	}
}
