using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace CommonUtils
{
	public class DataValidation
	{
		private static readonly CultureInfo _defaultCulture = new CultureInfo("en-GB");

		public static bool IsValidValue(object value, string validation, string type)
		{
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			return IsValidValue(value, validation, type, currentCulture);
		}

		public static bool IsValidValue(object value, string validation, string type, CultureInfo culture)
		{
			bool flag = true;
			if (!IsValidType(value, type, culture))
			{
				return false;
			}
			if (validation == null || validation == "")
			{
				return true;
			}
			if (type.Equals("int") || type.Equals("double") || type.Equals("float"))
			{
				flag = IsDoubleValid(value, validation, culture);
			}
			if (type.Equals("time"))
			{
				flag = IsTimeValid(value, Convert.ToInt32(validation, _defaultCulture), culture);
			}
			if (type.Equals("double_array") && !value.ToString().Equals(string.Empty))
			{
				string[] array = value.ToString().Split(',');
				foreach (string value2 in array)
				{
					flag &= IsDoubleValid(value2, validation, culture);
					if (!flag)
					{
						break;
					}
				}
			}
			return flag;
		}

		public static bool IsValidType(object value, string type)
		{
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			return IsValidType(value, type, currentCulture);
		}

		public static bool IsValidType(object value, string type, CultureInfo culture)
		{
			bool result = true;
			try
			{
				if (type.Equals("int"))
				{
					Convert.ToInt32(value, culture);
				}
				else if (type.Equals("double") || type.Equals("float"))
				{
					Convert.ToDouble(value, culture);
				}
				else if (type.Equals("double_array"))
				{
					if (!value.ToString().Equals(string.Empty))
					{
						string[] array = value.ToString().Split(',');
						for (int i = 0; i < array.Length; i++)
						{
							Convert.ToDouble(array[i], culture);
						}
					}
				}
				else if (type.Equals("time"))
				{
					result = IsTime(value, culture);
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		private static bool IsDoubleValid(object value, string validation, CultureInfo culture)
		{
			Regex regex = new Regex("\\d+-{1,2}\\d+");
			try
			{
				double num = Convert.ToDouble(value, culture);
				string[] array = validation.Split(',');
				foreach (string text in array)
				{
					if (text.Trim() == "")
					{
						break;
					}
					if (regex.IsMatch(text))
					{
						Regex regex2 = new Regex("-{0,1}\\d*\\.{0,1}\\d+");
						Match match = regex2.Match(text);
						double num2 = Convert.ToDouble(match.Value, _defaultCulture);
						double num3 = Convert.ToDouble(regex2.Match(text, match.Length + 1).Value, _defaultCulture);
						if (num2 <= num && num3 >= num)
						{
							return true;
						}
					}
					else if (Convert.ToDouble(text, _defaultCulture) == num)
					{
						return true;
					}
				}
			}
			catch (Exception)
			{
				return false;
			}
			return false;
		}

		private static bool IsTime(object value, CultureInfo culture)
		{
			try
			{
				string text = value.ToString();
				if (text.Trim() == "")
				{
					return false;
				}
				return new Regex("^[0-9]{0,2}:[0-9]{1,2}$").IsMatch(text);
			}
			catch (Exception)
			{
				return false;
			}
		}

		private static bool IsTimeValid(object value, int validation, CultureInfo culture)
		{
			try
			{
				string[] array = value.ToString().Split(':');
				int num = Convert.ToInt32(array[0]) * 60 + Convert.ToInt32(array[1]);
				return validation <= num;
			}
			catch (Exception)
			{
				return false;
			}
		}
	}
}
