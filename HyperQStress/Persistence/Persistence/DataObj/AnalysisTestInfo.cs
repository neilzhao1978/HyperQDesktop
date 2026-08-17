using System;

namespace Persistence.DataObj
{
	public class AnalysisTestInfo : BaseDataObject
	{
		public static string FIELD_PROTOCOL = "Protocol";

		public static string FIELD_STARTTIME = "StartTime";

		public static string FIELD_ENDTIME = "EndTime";

		public static string FIELD_STARTSTRESS = "StartStress";

		public static string FIELD_STARTRECOVERY = "StartRecovery";

		public static string FIELD_QRSPOS1 = "QRSPos1";

		public static string FIELD_QRSPOS2 = "QRSPos2";

		public static string FIELD_TESTTYPE = "TestType";

		public static string FIELD_TESTDEVICE = "TestDevice";

		private string _protocol;

		private DateTime _startTime;

		private DateTime _endTime;

		private int _startStress;

		private int _startRecovery;

		private int _qRSPos1;

		private int _qRSPos2;

		private string _testType;

		private string _testDevice;

		public string Protocol
		{
			get
			{
				return _protocol;
			}
			set
			{
				_protocol = value;
			}
		}

		public string TestDevice
		{
			get
			{
				return _testDevice;
			}
			set
			{
				_testDevice = value;
			}
		}

		public string TestType
		{
			get
			{
				return _testType;
			}
			set
			{
				_testType = value;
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

		public int StartStress
		{
			get
			{
				return _startStress;
			}
			set
			{
				_startStress = value;
			}
		}

		public int StartRecovery
		{
			get
			{
				return _startRecovery;
			}
			set
			{
				_startRecovery = value;
			}
		}

		public int QRSPos1
		{
			get
			{
				return _qRSPos1;
			}
			set
			{
				_qRSPos1 = value;
			}
		}

		public int QRSPos2
		{
			get
			{
				return _qRSPos2;
			}
			set
			{
				_qRSPos2 = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new AnalysisTestInfo();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Protocol");
			_keys.Add("StartTime");
			_keys.Add("EndTime");
			_keys.Add("StartStress");
			_keys.Add("StartRecovery");
			_keys.Add("QRSPos1");
			_keys.Add("QRSPos2");
			_keys.Add("TestType");
			_keys.Add("TestDevice");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Protocol"] = _protocol;
			_values["StartTime"] = _startTime;
			_values["EndTime"] = _endTime;
			_values["StartStress"] = _startStress;
			_values["StartRecovery"] = _startRecovery;
			_values["QRSPos1"] = _qRSPos1;
			_values["QRSPos2"] = _qRSPos2;
			_values["TestType"] = _testType;
			_values["TestDevice"] = _testDevice;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["Protocol"];
			if (obj != DBNull.Value)
			{
				_protocol = (string)obj;
			}
			object obj2 = _values["StartTime"];
			if (obj2 != DBNull.Value)
			{
				_startTime = (DateTime)obj2;
			}
			object obj3 = _values["EndTime"];
			if (obj3 != DBNull.Value)
			{
				_endTime = (DateTime)obj3;
			}
			object obj4 = _values["StartStress"];
			if (obj4 != DBNull.Value)
			{
				_startStress = (int)obj4;
			}
			object obj5 = _values["StartRecovery"];
			if (obj5 != DBNull.Value)
			{
				_startRecovery = (int)obj5;
			}
			object obj6 = _values["QRSPos1"];
			if (obj6 != DBNull.Value)
			{
				_qRSPos1 = (int)obj6;
			}
			object obj7 = _values["QRSPos2"];
			if (obj7 != DBNull.Value)
			{
				_qRSPos2 = (int)obj7;
			}
			object obj8 = _values["TestType"];
			if (obj8 != DBNull.Value)
			{
				_testType = (string)obj8;
			}
			object obj9 = _values["TestDevice"];
			if (obj9 != DBNull.Value)
			{
				_testDevice = (string)obj9;
			}
		}
	}
}
