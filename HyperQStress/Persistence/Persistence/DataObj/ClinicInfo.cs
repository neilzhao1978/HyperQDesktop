using System;

namespace Persistence.DataObj
{
	public class ClinicInfo : BaseDataObject
	{
		public static string FIELD_NAME = "Name";

		public static string FIELD_ADDRESS = "Address";

		public static string FIELD_PHYSICIANFIRSTNAME = "PhysicianFirstName";

		public static string FIELD_PHYSICIANLASTNAME = "PhysicianLastName";

		private string _name;

		private string _address;

		private string _physicianFirstName;

		private string _physicianLastName;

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

		public string Address
		{
			get
			{
				return _address;
			}
			set
			{
				_address = value;
			}
		}

		public string PhysicianFirstName
		{
			get
			{
				return _physicianFirstName;
			}
			set
			{
				_physicianFirstName = value;
			}
		}

		public string PhysicianLastName
		{
			get
			{
				return _physicianLastName;
			}
			set
			{
				_physicianLastName = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new ClinicInfo();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Name");
			_keys.Add("Address");
			_keys.Add("PhysicianFirstName");
			_keys.Add("PhysicianLastName");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Name"] = _name;
			_values["Address"] = _address;
			_values["PhysicianFirstName"] = _physicianFirstName;
			_values["PhysicianLastName"] = _physicianLastName;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["Name"];
			if (obj != DBNull.Value)
			{
				_name = (string)obj;
			}
			object obj2 = _values["Address"];
			if (obj2 != DBNull.Value)
			{
				_address = (string)obj2;
			}
			object obj3 = _values["PhysicianFirstName"];
			if (obj3 != DBNull.Value)
			{
				_physicianFirstName = (string)obj3;
			}
			object obj4 = _values["PhysicianLastName"];
			if (obj4 != DBNull.Value)
			{
				_physicianLastName = (string)obj4;
			}
		}
	}
}
