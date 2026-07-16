using System;

namespace Persistence.DataObj;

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
		object id = _values["Id"];
		if (id != DBNull.Value)
		{
			_id = (string)id;
		}
		object firstName = _values["FirstName"];
		if (firstName != DBNull.Value)
		{
			_firstName = (string)firstName;
		}
		object lastName = _values["LastName"];
		if (lastName != DBNull.Value)
		{
			_lastName = (string)lastName;
		}
		object birthDate = _values["BirthDate"];
		if (birthDate != DBNull.Value)
		{
			_birthDate = (DateTime)birthDate;
		}
		object isMale = _values["IsMale"];
		if (isMale != DBNull.Value)
		{
			_isMale = Convert.ToBoolean(isMale);
		}
		object weight = _values["Weight"];
		if (weight != DBNull.Value)
		{
			_weight = (float)weight;
		}
		object height = _values["Height"];
		if (height != DBNull.Value)
		{
			_height = (float)height;
		}
		object medicalHistory = _values["MedicalHistory"];
		if (medicalHistory != DBNull.Value)
		{
			_medicalHistory = (string)medicalHistory;
		}
	}
}
