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
			bool isValid = true;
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
				isValid = IsDoubleValid(value, validation, culture);
			}
			if (type.Equals("time"))
			{
				isValid = IsTimeValid(value, Convert.ToInt32(validation, _defaultCulture), culture);
			}
			if (type.Equals("double_array") && !value.ToString().Equals(string.Empty))
			{
				string[] valueParts = value.ToString().Split(',');
				foreach (string valuePart in valueParts)
				{
					isValid &= IsDoubleValid(valuePart, validation, culture);
					if (!isValid)
					{
						break;
					}
				}
			}
			return isValid;
		}

		public static bool IsValidType(object value, string type)
		{
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			return IsValidType(value, type, currentCulture);
		}

		public static bool IsValidType(object value, string type, CultureInfo culture)
		{
			bool isValid = true;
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
						string[] valueParts = value.ToString().Split(',');
						for (int i = 0; i < valueParts.Length; i++)
						{
							Convert.ToDouble(valueParts[i], culture);
						}
					}
				}
				else if (type.Equals("time"))
				{
					isValid = IsTime(value, culture);
				}
			}
			catch (Exception)
			{
				isValid = false;
			}
			return isValid;
		}

		private static bool IsDoubleValid(object value, string validation, CultureInfo culture)
		{
			Regex rangeRegex = new Regex("\\d+-{1,2}\\d+");
			try
			{
				double doubleValue = Convert.ToDouble(value, culture);
				string[] validationParts = validation.Split(',');
				foreach (string validationPart in validationParts)
				{
					if (validationPart.Trim() == "")
					{
						break;
					}
					if (rangeRegex.IsMatch(validationPart))
					{
						Regex numberRegex = new Regex("-{0,1}\\d*\\.{0,1}\\d+");
						Match minMatch = numberRegex.Match(validationPart);
						double rangeMin = Convert.ToDouble(minMatch.Value, _defaultCulture);
						double rangeMax = Convert.ToDouble(numberRegex.Match(validationPart, minMatch.Length + 1).Value, _defaultCulture);
						if (rangeMin <= doubleValue && rangeMax >= doubleValue)
						{
							return true;
						}
					}
					else if (Convert.ToDouble(validationPart, _defaultCulture) == doubleValue)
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
				string timeString = value.ToString();
				if (timeString.Trim() == "")
				{
					return false;
				}
				return new Regex("^[0-9]{0,2}:[0-9]{1,2}$").IsMatch(timeString);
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
				string[] timeParts = value.ToString().Split(':');
				int totalMinutes = Convert.ToInt32(timeParts[0]) * 60 + Convert.ToInt32(timeParts[1]);
				return validation <= totalMinutes;
			}
			catch (Exception)
			{
				return false;
			}
		}
	}
}
