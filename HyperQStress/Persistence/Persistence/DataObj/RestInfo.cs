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
			object techIDValue = _values["TechID"];
			if (techIDValue != DBNull.Value)
			{
				_techID = (string)techIDValue;
			}
			object physicianIDValue = _values["PhysicianID"];
			if (physicianIDValue != DBNull.Value)
			{
				_physicianID = (string)physicianIDValue;
			}
			object patientIDValue = _values["PatientID"];
			if (patientIDValue != DBNull.Value)
			{
				_patientID = (string)patientIDValue;
			}
			object reasonValue = _values["Reason"];
			if (reasonValue != DBNull.Value)
			{
				_reason = (string)reasonValue;
			}
			object medicationsValue = _values["Medications"];
			if (medicationsValue != DBNull.Value)
			{
				_medications = (string)medicationsValue;
			}
			object reasonForEndingValue = _values["ReasonForEnding"];
			if (reasonForEndingValue != DBNull.Value)
			{
				_reasonForEnding = (string)reasonForEndingValue;
			}
			object interpretationValue = _values["Interpretation"];
			if (interpretationValue != DBNull.Value)
			{
				_interpretation = (string)interpretationValue;
			}
			object startTimeValue = _values["StartTime"];
			if (startTimeValue != DBNull.Value)
			{
				_startTime = (DateTime)startTimeValue;
			}
			object endTimeValue = _values["EndTime"];
			if (endTimeValue != DBNull.Value)
			{
				_endTime = (DateTime)endTimeValue;
			}
			object softwareVersionValue = _values["SoftwareVersion"];
			if (softwareVersionValue != DBNull.Value)
			{
				_softwareVersion = (string)softwareVersionValue;
			}
			object daqDeviceTypeValue = _values["DAQDeviceType"];
			if (daqDeviceTypeValue != DBNull.Value)
			{
				_dAQDeviceType = (int)daqDeviceTypeValue;
			}
			object engineConfigIDValue = _values["EngineConfigID"];
			if (engineConfigIDValue != DBNull.Value)
			{
				_engineConfigID = (int)engineConfigIDValue;
			}
			object siteIDValue = _values["SiteID"];
			if (siteIDValue != DBNull.Value)
			{
				_siteID = (string)siteIDValue;
			}
		}
	}
}
