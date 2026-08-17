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
			object protocolValue = _values["Protocol"];
			if (protocolValue != DBNull.Value)
			{
				_protocol = (string)protocolValue;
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
			object startStressValue = _values["StartStress"];
			if (startStressValue != DBNull.Value)
			{
				_startStress = (int)startStressValue;
			}
			object startRecoveryValue = _values["StartRecovery"];
			if (startRecoveryValue != DBNull.Value)
			{
				_startRecovery = (int)startRecoveryValue;
			}
			object qrsPos1Value = _values["QRSPos1"];
			if (qrsPos1Value != DBNull.Value)
			{
				_qRSPos1 = (int)qrsPos1Value;
			}
			object qrsPos2Value = _values["QRSPos2"];
			if (qrsPos2Value != DBNull.Value)
			{
				_qRSPos2 = (int)qrsPos2Value;
			}
			object testTypeValue = _values["TestType"];
			if (testTypeValue != DBNull.Value)
			{
				_testType = (string)testTypeValue;
			}
			object testDeviceValue = _values["TestDevice"];
			if (testDeviceValue != DBNull.Value)
			{
				_testDevice = (string)testDeviceValue;
			}
		}
	}
}
