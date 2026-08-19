namespace BSPAccess
{
	public class DeviceRevision
	{
		private int _revisionOfIm;

		private int _serialNumberOfIm;

		private int _revisionOfSam;

		private int _serialNumberOfSam;

		public int SerialNumberOfSam => _serialNumberOfSam;

		public int RevisionOfSam => _revisionOfSam;

		public int SerialNumberOfIm => _serialNumberOfIm;

		public int RevisionOfIm => _revisionOfIm;

		public DeviceRevision(int revisionOfIm, int serialNumberOfIm, int revisionOfSam, int serialNumberOfSam)
		{
			_revisionOfIm = revisionOfIm;
			_serialNumberOfIm = serialNumberOfIm;
			_revisionOfSam = revisionOfSam;
			_serialNumberOfSam = serialNumberOfSam;
		}
	}
}
