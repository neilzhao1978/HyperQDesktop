using System;

namespace Persistence.DataObj
{
	public class TestInfo : BaseDataObject
	{
		public static string FIELD_TECHID = "TechID";

		public static string FIELD_PHYSICIANID = "PhysicianID";

		public static string FIELD_PROTOCOLID = "ProtocolID";

		public static string FIELD_PATIENTID = "PatientID";

		public static string FIELD_REASON = "Reason";

		public static string FIELD_MEDICATIONS = "Medications";

		public static string FIELD_REASONFORENDING = "ReasonForEnding";

		public static string FIELD_INTERPRETATION = "Interpretation";

		public static string FIELD_STARTTIME = "StartTime";

		public static string FIELD_ENDTIME = "EndTime";

		public static string FIELD_SOFTWAREVERSION = "SoftwareVersion";

		public static string FIELD_DAQDEVICETYPE = "DAQDeviceType";

		public static string FIELD_DIRTYFLAG = "DirtyFlag";

		public static string FIELD_ENGINECONFIGID = "EngineConfigID";

		public static string FIELD_SITEID = "SiteID";

		public static string FIELD_MAXHR = "MaxHR";

		public static string FIELD_TARGETHRPERCENT = "TargetHRPercent";

		private string _techID;

		private string _physicianID;

		private string _protocolID;

		private string _patientID;

		private string _reason;

		private string _medications;

		private string _reasonForEnding;

		private string _interpretation;

		private DateTime _startTime;

		private DateTime _endTime;

		private string _softwareVersion;

		private int _dAQDeviceType;

		private bool _dirtyFlag;

		private int _engineConfigID;

		private string _siteID;

		private int _maxHR;

		private int _targetHRPercent;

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

		public string ProtocolID
		{
			get
			{
				return _protocolID;
			}
			set
			{
				_protocolID = value;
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

		public bool DirtyFlag
		{
			get
			{
				return _dirtyFlag;
			}
			set
			{
				_dirtyFlag = value;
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

		public int MaxHR
		{
			get
			{
				return _maxHR;
			}
			set
			{
				_maxHR = value;
			}
		}

		public int TargetHRPercent
		{
			get
			{
				return _targetHRPercent;
			}
			set
			{
				_targetHRPercent = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new TestInfo();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("TechID");
			_keys.Add("PhysicianID");
			_keys.Add("ProtocolID");
			_keys.Add("PatientID");
			_keys.Add("Reason");
			_keys.Add("Medications");
			_keys.Add("ReasonForEnding");
			_keys.Add("Interpretation");
			_keys.Add("StartTime");
			_keys.Add("EndTime");
			_keys.Add("SoftwareVersion");
			_keys.Add("DAQDeviceType");
			_keys.Add("DirtyFlag");
			_keys.Add("EngineConfigID");
			_keys.Add("SiteID");
			_keys.Add("MaxHR");
			_keys.Add("TargetHRPercent");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["TechID"] = _techID;
			_values["PhysicianID"] = _physicianID;
			_values["ProtocolID"] = _protocolID;
			_values["PatientID"] = _patientID;
			_values["Reason"] = _reason;
			_values["Medications"] = _medications;
			_values["ReasonForEnding"] = _reasonForEnding;
			_values["Interpretation"] = _interpretation;
			_values["StartTime"] = _startTime;
			_values["EndTime"] = _endTime;
			_values["SoftwareVersion"] = _softwareVersion;
			_values["DAQDeviceType"] = _dAQDeviceType;
			_values["DirtyFlag"] = _dirtyFlag;
			_values["EngineConfigID"] = _engineConfigID;
			_values["SiteID"] = _siteID;
			_values["MaxHR"] = _maxHR;
			_values["TargetHRPercent"] = _targetHRPercent;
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
			object obj3 = _values["ProtocolID"];
			if (obj3 != DBNull.Value)
			{
				_protocolID = (string)obj3;
			}
			object obj4 = _values["PatientID"];
			if (obj4 != DBNull.Value)
			{
				_patientID = (string)obj4;
			}
			object obj5 = _values["Reason"];
			if (obj5 != DBNull.Value)
			{
				_reason = (string)obj5;
			}
			object obj6 = _values["Medications"];
			if (obj6 != DBNull.Value)
			{
				_medications = (string)obj6;
			}
			object obj7 = _values["ReasonForEnding"];
			if (obj7 != DBNull.Value)
			{
				_reasonForEnding = (string)obj7;
			}
			object obj8 = _values["Interpretation"];
			if (obj8 != DBNull.Value)
			{
				_interpretation = (string)obj8;
			}
			object obj9 = _values["StartTime"];
			if (obj9 != DBNull.Value)
			{
				_startTime = (DateTime)obj9;
			}
			object obj10 = _values["EndTime"];
			if (obj10 != DBNull.Value)
			{
				_endTime = (DateTime)obj10;
			}
			object obj11 = _values["SoftwareVersion"];
			if (obj11 != DBNull.Value)
			{
				_softwareVersion = (string)obj11;
			}
			object obj12 = _values["DAQDeviceType"];
			if (obj12 != DBNull.Value)
			{
				_dAQDeviceType = (int)obj12;
			}
			object obj13 = _values["DirtyFlag"];
			if (obj13 != DBNull.Value)
			{
				_dirtyFlag = Convert.ToBoolean(obj13);
			}
			object obj14 = _values["EngineConfigID"];
			if (obj14 != DBNull.Value)
			{
				_engineConfigID = (int)obj14;
			}
			object obj15 = _values["SiteID"];
			if (obj15 != DBNull.Value)
			{
				_siteID = (string)obj15;
			}
			object obj16 = _values["MaxHR"];
			if (obj16 != DBNull.Value)
			{
				_maxHR = (int)obj16;
			}
			object obj17 = _values["TargetHRPercent"];
			if (obj17 != DBNull.Value)
			{
				_targetHRPercent = (int)obj17;
			}
		}
	}
}
