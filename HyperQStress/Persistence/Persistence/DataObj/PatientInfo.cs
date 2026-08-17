using System;

namespace Persistence.DataObj
{
	public class PatientInfo : BaseDataObject
	{
		public static string FIELD_ID = "Id";

		public static string FIELD_FIRSTNAME = "FirstName";

		public static string FIELD_LASTNAME = "LastName";

		public static string FIELD_BIRTHDATE = "BirthDate";

		public static string FIELD_ISMALE = "IsMale";

		public static string FIELD_WEIGHT = "Weight";

		public static string FIELD_HEIGHT = "Height";

		public static string FIELD_MEDICALHISTORY = "MedicalHistory";

		private string _id;

		private string _firstName;

		private string _lastName;

		private DateTime _birthDate;

		private bool _isMale;

		private float _weight;

		private float _height;

		private string _medicalHistory;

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

		public string FirstName
		{
			get
			{
				return _firstName;
			}
			set
			{
				_firstName = value;
			}
		}

		public string LastName
		{
			get
			{
				return _lastName;
			}
			set
			{
				_lastName = value;
			}
		}

		public DateTime BirthDate
		{
			get
			{
				return _birthDate;
			}
			set
			{
				_birthDate = value;
			}
		}

		public bool IsMale
		{
			get
			{
				return _isMale;
			}
			set
			{
				_isMale = value;
			}
		}

		public float Weight
		{
			get
			{
				return _weight;
			}
			set
			{
				_weight = value;
			}
		}

		public float Height
		{
			get
			{
				return _height;
			}
			set
			{
				_height = value;
			}
		}

		public string MedicalHistory
		{
			get
			{
				return _medicalHistory;
			}
			set
			{
				_medicalHistory = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new PatientInfo();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Id");
			_keys.Add("FirstName");
			_keys.Add("LastName");
			_keys.Add("BirthDate");
			_keys.Add("IsMale");
			_keys.Add("Weight");
			_keys.Add("Height");
			_keys.Add("MedicalHistory");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Id"] = _id;
			_values["FirstName"] = _firstName;
			_values["LastName"] = _lastName;
			_values["BirthDate"] = _birthDate;
			_values["IsMale"] = _isMale;
			_values["Weight"] = _weight;
			_values["Height"] = _height;
			_values["MedicalHistory"] = _medicalHistory;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["Id"];
			if (obj != DBNull.Value)
			{
				_id = (string)obj;
			}
			object obj2 = _values["FirstName"];
			if (obj2 != DBNull.Value)
			{
				_firstName = (string)obj2;
			}
			object obj3 = _values["LastName"];
			if (obj3 != DBNull.Value)
			{
				_lastName = (string)obj3;
			}
			object obj4 = _values["BirthDate"];
			if (obj4 != DBNull.Value)
			{
				_birthDate = (DateTime)obj4;
			}
			object obj5 = _values["IsMale"];
			if (obj5 != DBNull.Value)
			{
				_isMale = Convert.ToBoolean(obj5);
			}
			object obj6 = _values["Weight"];
			if (obj6 != DBNull.Value)
			{
				_weight = (float)obj6;
			}
			object obj7 = _values["Height"];
			if (obj7 != DBNull.Value)
			{
				_height = (float)obj7;
			}
			object obj8 = _values["MedicalHistory"];
			if (obj8 != DBNull.Value)
			{
				_medicalHistory = (string)obj8;
			}
		}
	}
}
