using System;

namespace Persistence.DataObj
{
	public class RestInfo : BaseDataObject
	{
		public static string FIELD_TECHID = "TechID";

		public static string FIELD_PHYSICIANID = "PhysicianID";

		public static string FIELD_PATIENTID = "PatientID";

		public static string FIELD_REASON = "Reason";

		public static string FIELD_MEDICATIONS = "Medications";

		public static string FIELD_REASONFORENDING = "ReasonForEnding";

		public static string FIELD_INTERPRETATION = "Interpretation";

		public static string FIELD_STARTTIME = "StartTime";

		public static string FIELD_ENDTIME = "EndTime";

		public static string FIELD_SOFTWAREVERSION = "SoftwareVersion";

		public static string FIELD_DAQDEVICETYPE = "DAQDeviceType";

		public static string FIELD_ENGINECONFIGID = "EngineConfigID";

		public static string FIELD_SITEID = "SiteID";

		private string _techID;

		private string _physicianID;

		private string _patientID;

		private string _reason;

		private string _medications;

		private string _reasonForEnding;

		private string _interpretation;

		private DateTime _startTime;

		private DateTime _endTime;

		private string _softwareVersion;

		private int _dAQDeviceType;

		private int _engineConfigID;

		private string _siteID;

		public string TechID
		{
			get
			{
				return _techID;
			}
			set
			{
				_techID = value;
			}
		}

		public string PhysicianID
		{
			get
			{
				return _physicianID;
			}
			set
			{
				_physicianID = value;
			}
		}

		public string PatientID
		{
			get
			{
				return _patientID;
			}
			set
			{
				_patientID = value;
			}
		}

		public string Reason
		{
			get
			{
				return _reason;
			}
			set
			{
				_reason = value;
			}
		}

		public string Medications
		{
			get
			{
				return _medications;
			}
			set
			{
				_medications = value;
			}
		}

		public string ReasonForEnding
		{
			get
			{
				return _reasonForEnding;
			}
			set
			{
				_reasonForEnding = value;
			}
		}

		public string Interpretation
		{
			get
			{
				return _interpretation;
			}
			set
			{
				_interpretation = value;
			}
		}

		public DateTime StartTime
		{
			get
			{
				return _startTime;
			}
			set
			{
				_startTime = value;
			}
		}

		public DateTime EndTime
		{
			get
			{
				return _endTime;
			}
			set
			{
				_endTime = value;
			}
		}

		public string SoftwareVersion
		{
			get
			{
				return _softwareVersion;
			}
			set
			{
				_softwareVersion = value;
			}
		}

		public int DAQDeviceType
		{
			get
			{
				return _dAQDeviceType;
			}
			set
			{
				_dAQDeviceType = value;
			}
		}

		public int EngineConfigID
		{
			get
			{
				return _engineConfigID;
			}
			set
			{
				_engineConfigID = value;
			}
		}

		public string SiteID
		{
			get
			{
				return _siteID;
			}
			set
			{
				_siteID = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new RestInfo();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("TechID");
			_keys.Add("PhysicianID");
			_keys.Add("PatientID");
			_keys.Add("Reason");
			_keys.Add("Medications");
			_keys.Add("ReasonForEnding");
			_keys.Add("Interpretation");
			_keys.Add("StartTime");
			_keys.Add("EndTime");
			_keys.Add("SoftwareVersion");
			_keys.Add("DAQDeviceType");
			_keys.Add("EngineConfigID");
			_keys.Add("SiteID");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["TechID"] = _techID;
			_values["PhysicianID"] = _physicianID;
			_values["PatientID"] = _patientID;
			_values["Reason"] = _reason;
			_values["Medications"] = _medications;
			_values["ReasonForEnding"] = _reasonForEnding;
			_values["Interpretation"] = _interpretation;
			_values["StartTime"] = _startTime;
			_values["EndTime"] = _endTime;
			_values["SoftwareVersion"] = _softwareVersion;
			_values["DAQDeviceType"] = _dAQDeviceType;
			_values["EngineConfigID"] = _engineConfigID;
			_values["SiteID"] = _siteID;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["TechID"];
			if (obj != DBNull.Value)
			{
				_techID = (string)obj;
			}
			object obj2 = _values["PhysicianID"];
			if (obj2 != DBNull.Value)
			{
				_physicianID = (string)obj2;
			}
			object obj3 = _values["PatientID"];
			if (obj3 != DBNull.Value)
			{
				_patientID = (string)obj3;
			}
			object obj4 = _values["Reason"];
			if (obj4 != DBNull.Value)
			{
				_reason = (string)obj4;
			}
			object obj5 = _values["Medications"];
			if (obj5 != DBNull.Value)
			{
				_medications = (string)obj5;
			}
			object obj6 = _values["ReasonForEnding"];
			if (obj6 != DBNull.Value)
			{
				_reasonForEnding = (string)obj6;
			}
			object obj7 = _values["Interpretation"];
			if (obj7 != DBNull.Value)
			{
				_interpretation = (string)obj7;
			}
			object obj8 = _values["StartTime"];
			if (obj8 != DBNull.Value)
			{
				_startTime = (DateTime)obj8;
			}
			object obj9 = _values["EndTime"];
			if (obj9 != DBNull.Value)
			{
				_endTime = (DateTime)obj9;
			}
			object obj10 = _values["SoftwareVersion"];
			if (obj10 != DBNull.Value)
			{
				_softwareVersion = (string)obj10;
			}
			object obj11 = _values["DAQDeviceType"];
			if (obj11 != DBNull.Value)
			{
				_dAQDeviceType = (int)obj11;
			}
			object obj12 = _values["EngineConfigID"];
			if (obj12 != DBNull.Value)
			{
				_engineConfigID = (int)obj12;
			}
			object obj13 = _values["SiteID"];
			if (obj13 != DBNull.Value)
			{
				_siteID = (string)obj13;
			}
		}
	}
}
