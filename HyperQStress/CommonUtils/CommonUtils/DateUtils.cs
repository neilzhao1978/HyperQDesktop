using System;
using System.Text;

namespace CommonUtils
{
	public class DateUtils
	{
		public static string TimeToString(int sec)
		{
			int num = sec / 3600;
			int num2 = (sec - num * 3600) / 60;
			int num3 = sec - num2 * 60 - num * 3600;
			StringBuilder stringBuilder = new StringBuilder();
			if (num > 0)
			{
				if (num < 10)
				{
					stringBuilder.Append("0");
				}
				stringBuilder.Append(num);
				stringBuilder.Append(":");
			}
			if (num2 > 0)
			{
				if (num2 < 10)
				{
					stringBuilder.Append("0");
				}
				stringBuilder.Append(num2);
				stringBuilder.Append(":");
			}
			else
			{
				stringBuilder.Append("00:");
			}
			if (num3 > 0)
			{
				if (num3 < 10)
				{
					stringBuilder.Append("0");
				}
				stringBuilder.Append(num3);
			}
			else
			{
				stringBuilder.Append("00");
			}
			return stringBuilder.ToString();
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
