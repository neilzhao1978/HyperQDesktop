using System;

namespace Persistence.DataObj
{
	public class TechnicianInfo : BaseDataObject
	{
		public static string FIELD_ID = "Id";

		public static string FIELD_NAME = "Name";

		private string _id;

		private string _name;

		public string Id
		{
			get
			{
				return _id;
			}
			set
			{
				_id = value;
			}
		}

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
			return new TechnicianInfo();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Id");
			_keys.Add("Name");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Id"] = _id;
			_values["Name"] = _name;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["Id"];
			if (obj != DBNull.Value)
			{
				_id = (string)obj;
			}
			object obj2 = _values["Name"];
			if (obj2 != DBNull.Value)
			{
				_name = (string)obj2;
			}
		}
	}
}
