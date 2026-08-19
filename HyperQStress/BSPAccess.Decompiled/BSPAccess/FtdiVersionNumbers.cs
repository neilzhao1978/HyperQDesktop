namespace BSPAccess
{
	public class FtdiVersionNumbers
	{
		public class VersionNumber
		{
			private readonly byte _major;

			private readonly byte _minor;

			private readonly byte _build;

			public byte Build => _build;

			public byte Minor => _minor;

			public byte Major => _major;

			public VersionNumber(byte major, byte minor, byte build)
			{
				_major = major;
				_minor = minor;
				_build = build;
			}
		}

		private readonly VersionNumber _versionOfLibrary;

		private readonly VersionNumber _versionOfDriver;

		public VersionNumber VersionOfDriver => _versionOfDriver;

		public VersionNumber VersionOfLibrary => _versionOfLibrary;

		public FtdiVersionNumbers(VersionNumber versionOfLibrary, VersionNumber versionOfDriver)
		{
			_versionOfLibrary = versionOfLibrary;
			_versionOfDriver = versionOfDriver;
		}
	}
}
