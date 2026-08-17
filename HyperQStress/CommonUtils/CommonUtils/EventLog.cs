using System.Diagnostics;

namespace CommonUtils
{
	public class EventLog
	{
		public static void WriteLogEntry(string text, EventLogEntryType entryType)
		{
			System.Diagnostics.EventLog.WriteEntry("Application", text, entryType);
		}

		public static void WriteLogInfoEntry(string text)
		{
			System.Diagnostics.EventLog.WriteEntry("Application", text, EventLogEntryType.Information);
		}

		public static void WriteLogErrorEntry(string text)
		{
			System.Diagnostics.EventLog.WriteEntry("Application", text, EventLogEntryType.Error);
		}
	}
}
