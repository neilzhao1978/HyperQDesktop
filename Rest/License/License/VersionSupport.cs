using System;

namespace License
{
	public class VersionSupport
	{
		private static readonly Version[] restLicenseVersions = new Version[2]
		{
			new Version("1.5.1"),
			new Version("1.7.1")
		};

		private static readonly Version[] stressLicenseVersions = new Version[1]
		{
			new Version("1.2.0")
		};

		private static Version FindPreviousVersion(Version[] versions, Version productVersion)
		{
			if (versions == null || versions.Length == 0)
			{
				return null;
			}
			if (versions.Length == 1)
			{
				return versions[0];
			}
			for (int i = 1; i < versions.Length; i++)
			{
				if (versions[i] >= productVersion)
				{
					return versions[i - 1];
				}
			}
			return versions[versions.Length - 1];
		}
	}
}
