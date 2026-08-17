using System;

namespace PublicClass
{
	public static class CalculationDate
	{
		public static string calculationDate(DateTime beginDateTime, DateTime endDateTime)
		{
			if (beginDateTime > endDateTime)
			{
				throw new Exception("开始时间应小于或等与结束时间！");
			}
			int monthDiff = endDateTime.Month - beginDateTime.Month + 12 * (endDateTime.Year - beginDateTime.Year);
			int adjustedMonths = ((beginDateTime.AddMonths(monthDiff) > endDateTime) ? (monthDiff - 1) : monthDiff);
			int years = adjustedMonths / 12;
			int months = adjustedMonths % 12;
			DateTime anchorDate = beginDateTime.AddMonths(adjustedMonths);
			double totalDays = (endDateTime - anchorDate).TotalDays;
			return years.ToString();
		}

		public static int calculationAge(DateTime beginDateTime, DateTime endDateTime)
		{
			if (beginDateTime > endDateTime)
			{
				throw new Exception("开始时间应小于或等与结束时间！");
			}
			int monthDiff = endDateTime.Month - beginDateTime.Month + 12 * (endDateTime.Year - beginDateTime.Year);
			int adjustedMonths = ((beginDateTime.AddMonths(monthDiff) > endDateTime) ? (monthDiff - 1) : monthDiff);
			return adjustedMonths / 12;
		}
	}
}
