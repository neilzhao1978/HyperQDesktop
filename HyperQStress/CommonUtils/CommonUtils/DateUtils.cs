using System;
using System.Text;

namespace CommonUtils
{
	public class DateUtils
	{
		public static string TimeToString(int sec)
		{
			int hours = sec / 3600;
			int minutes = (sec - hours * 3600) / 60;
			int seconds = sec - minutes * 60 - hours * 3600;
			StringBuilder timeBuilder = new StringBuilder();
			if (hours > 0)
			{
				if (hours < 10)
				{
					timeBuilder.Append("0");
				}
				timeBuilder.Append(hours);
				timeBuilder.Append(":");
			}
			if (minutes > 0)
			{
				if (minutes < 10)
				{
					timeBuilder.Append("0");
				}
				timeBuilder.Append(minutes);
				timeBuilder.Append(":");
			}
			else
			{
				timeBuilder.Append("00:");
			}
			if (seconds > 0)
			{
				if (seconds < 10)
				{
					timeBuilder.Append("0");
				}
				timeBuilder.Append(seconds);
			}
			else
			{
				timeBuilder.Append("00");
			}
			return timeBuilder.ToString();
		}

		public static int TimeDiffInSec(DateTime time1, DateTime time2)
		{
			return (int)(time2 - time1).TotalSeconds;
		}

		public static int GetAge(DateTime birthDate, DateTime testDate)
		{
			return testDate.Year - birthDate.Year - ((birthDate.Month > testDate.Month) ? 1 : ((birthDate.Month == testDate.Month) ? ((birthDate.Day > testDate.Day) ? 1 : 0) : 0));
		}

		public static string FixDateChars(string date)
		{
			if (date.Contains("-"))
			{
				date = date.Replace('-', '/');
			}
			if (date.Contains("."))
			{
				date = date.Replace('.', '/');
			}
			return date;
		}
	}
}
