using System;

namespace CommonUtils
{
	public class Version
	{
		public int Major { get; set; }

		public int Minor { get; set; }

		public int Build { get; set; }

		public Version()
		{
			Major = 0;
			Minor = 0;
			Build = 0;
		}

		public Version(string version)
		{
			Version version2 = (Version)version;
			Major = version2.Major;
			Minor = version2.Minor;
			Build = version2.Build;
		}

		public static bool operator >(Version a, Version b)
		{
			if (a.Major <= b.Major && (a.Major != b.Major || a.Minor <= b.Minor))
			{
				if (a.Major == b.Major && a.Minor == b.Minor)
				{
					return a.Build > b.Build;
				}
				return false;
			}
			return true;
		}

		public static bool operator <(Version a, Version b)
		{
			if (a.Major >= b.Major && (a.Major != b.Major || a.Minor >= b.Minor))
			{
				if (a.Major == b.Major && a.Minor == b.Minor)
				{
					return a.Build < b.Build;
				}
				return false;
			}
			return true;
		}

		public static bool operator >=(Version a, Version b)
		{
			if (a.Major <= b.Major && (a.Major != b.Major || a.Minor <= b.Minor) && (a.Major != b.Major || a.Minor != b.Minor || a.Build <= b.Build))
			{
				if (a.Major == b.Major && a.Minor == b.Minor)
				{
					return a.Build == b.Build;
				}
				return false;
			}
			return true;
		}

		public static bool operator <=(Version a, Version b)
		{
			if (a.Major >= b.Major && (a.Major != b.Major || a.Minor >= b.Minor) && (a.Major != b.Major || a.Minor != b.Minor || a.Build >= b.Build))
			{
				if (a.Major == b.Major && a.Minor == b.Minor)
				{
					return a.Build == b.Build;
				}
				return false;
			}
			return true;
		}

		public static bool operator ==(Version a, Version b)
		{
			if (a.Major == b.Major && a.Minor == b.Minor)
			{
				return a.Build == b.Build;
			}
			return false;
		}

		public static bool operator !=(Version a, Version b)
		{
			if (a.Major == b.Major && a.Minor == b.Minor)
			{
				return a.Build != b.Build;
			}
			return true;
		}

		public static Version operator -(Version a, Version b)
		{
			return new Version
			{
				Major = Math.Max(a.Major - b.Major, 0),
				Minor = Math.Max(a.Minor - b.Minor, 0),
				Build = Math.Max(a.Build - b.Build, 0)
			};
		}

		public static Version operator +(Version a, Version b)
		{
			return new Version
			{
				Major = a.Major + b.Major,
				Minor = a.Minor + b.Minor,
				Build = a.Build + b.Build
			};
		}

		public static explicit operator Version(string stringValue)
		{
			Version version = new Version();
			if (!string.IsNullOrEmpty(stringValue))
			{
				string[] array = stringValue.Split('.');
				if (array.Length != 0 && int.TryParse(array[0], out var result))
				{
					version.Major = result;
					if (array.Length > 1 && int.TryParse(array[1], out result))
					{
						version.Minor = result;
						if (array.Length > 2 && int.TryParse(array[2], out result))
						{
							version.Build = result;
						}
					}
				}
			}
			return version;
		}

		public override string ToString()
		{
			return $"{Major}.{Minor}.{Build}";
		}

		public override bool Equals(object obj)
		{
			Version version = obj as Version;
			if (version == null)
			{
				return false;
			}
			return this == version;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
