using System;
using System.Diagnostics;
using System.Management;
using log4net;

namespace CommonUtils
{
	public class DiskInfo
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(DiskInfo));

		public static int GetFreeSpace(string drive)
		{
			int result = 10000;
			try
			{
				if (drive.Length > 2)
				{
					drive = drive.Substring(0, 2);
				}
				if (drive.Length < 2)
				{
					drive += ":";
				}
				if (drive != null)
				{
					ManagementObject managementObject = new ManagementObject($"Win32_LogicalDisk.DeviceID=\"{drive}\"");
					managementObject.Get();
					if (managementObject["FreeSpace"] != null)
					{
						result = (int)(Convert.ToInt64(managementObject["FreeSpace"]) / 1024 / 1024);
					}
				}
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
			return result;
		}

		public static int GetAvailableRAM()
		{
			return (int)new PerformanceCounter("Memory", "Available MBytes").NextValue();
		}
	}
}
