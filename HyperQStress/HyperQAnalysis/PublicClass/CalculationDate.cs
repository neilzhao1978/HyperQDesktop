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
			int num = endDateTime.Month - beginDateTime.Month + 12 * (endDateTime.Year - beginDateTime.Year);
			int num2 = ((beginDateTime.AddMonths(num) > endDateTime) ? (num - 1) : num);
			int num3 = num2 / 12;
			int num4 = num2 % 12;
			DateTime dateTime = beginDateTime.AddMonths(num2);
			double totalDays = (endDateTime - dateTime).TotalDays;
			return num3.ToString();
		}

		public static int calculationAge(DateTime beginDateTime, DateTime endDateTime)
		{
			if (beginDateTime > endDateTime)
			{
				throw new Exception("开始时间应小于或等与结束时间！");
			}
			int num = endDateTime.Month - beginDateTime.Month + 12 * (endDateTime.Year - beginDateTime.Year);
			int num2 = ((beginDateTime.AddMonths(num) > endDateTime) ? (num - 1) : num);
			return num2 / 12;
		}
	}
}
