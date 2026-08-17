namespace CommonUtils
{
	public class TestFilesInfo
	{
		public string Id { get; set; }

		public string FirstName { get; set; }

		public string LastName { get; set; }

		public string Date { get; set; }

		public string PatientFilename { get; set; }

		public string DataFilename { get; set; }

		public string DateFormat { get; set; }

		public string TestType { get; set; }

		public DeviceType DeviceType { get; set; }

		public string ToCsv()
		{
			return string.Join(",", ToStringArray());
		}

		public string[] ToStringArray()
		{
			return new string[9]
			{
				Id,
				FirstName,
				LastName,
				Date,
				PatientFilename,
				DataFilename,
				DateFormat,
				TestType,
				DeviceType.ToString()
			};
		}
	}
}
