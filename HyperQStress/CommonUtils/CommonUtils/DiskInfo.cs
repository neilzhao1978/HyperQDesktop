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
			int freeSpaceMB = 10000;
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
					ManagementObject logicalDisk = new ManagementObject($"Win32_LogicalDisk.DeviceID=\"{drive}\"");
					logicalDisk.Get();
					if (logicalDisk["FreeSpace"] != null)
					{
						freeSpaceMB = (int)(Convert.ToInt64(logicalDisk["FreeSpace"]) / 1024 / 1024);
					}
				}
			}
			catch (Exception ex)
			{
				_log.Error(ex);
			}
			return freeSpaceMB;
		}

		public static int GetAvailableRAM()
		{
			return (int)new PerformanceCounter("Memory", "Available MBytes").NextValue();
		}
	}
}
