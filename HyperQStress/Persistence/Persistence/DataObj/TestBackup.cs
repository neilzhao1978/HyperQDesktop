using System;

namespace Persistence.DataObj
{
	public class TestBackup : BaseDataObject
	{
		public static string FIELD_TESTID = "TestId";

		public static string FIELD_BACKUPTIME = "BackupTime";

		private string _testId;

		private DateTime _backupTime;

		public string TestId
		{
			get
			{
				return _testId;
			}
			set
			{
				_testId = value;
			}
		}

		public DateTime BackupTime
		{
			get
			{
				return _backupTime;
			}
			set
			{
				_backupTime = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new TestBackup();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("TestId");
			_keys.Add("BackupTime");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["TestId"] = _testId;
			_values["BackupTime"] = _backupTime;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["TestId"];
			if (obj != DBNull.Value)
			{
				_testId = (string)obj;
			}
			object obj2 = _values["BackupTime"];
			if (obj2 != DBNull.Value)
			{
				_backupTime = (DateTime)obj2;
			}
		}
	}
}
