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
			Version parsedVersion = (Version)version;
			Major = parsedVersion.Major;
			Minor = parsedVersion.Minor;
			Build = parsedVersion.Build;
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
			Version parsedVersion = new Version();
			if (!string.IsNullOrEmpty(stringValue))
			{
				string[] versionParts = stringValue.Split('.');
				if (versionParts.Length != 0 && int.TryParse(versionParts[0], out var partValue))
				{
					parsedVersion.Major = partValue;
					if (versionParts.Length > 1 && int.TryParse(versionParts[1], out partValue))
					{
						parsedVersion.Minor = partValue;
						if (versionParts.Length > 2 && int.TryParse(versionParts[2], out partValue))
						{
							parsedVersion.Build = partValue;
						}
					}
				}
			}
			return parsedVersion;
		}

		public override string ToString()
		{
			return $"{Major}.{Minor}.{Build}";
		}

		public override bool Equals(object obj)
		{
			Version otherVersion = obj as Version;
			if (otherVersion == null)
			{
				return false;
			}
			return this == otherVersion;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
