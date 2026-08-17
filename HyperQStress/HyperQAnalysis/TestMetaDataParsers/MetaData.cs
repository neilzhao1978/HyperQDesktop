namespace HyperQAnalysis.TestMetaDataParsers
{
	public class MetaData
	{
		public enum TestProtocolType
		{
			Regular,
			Stress
		}

		public enum GenderType
		{
			Male,
			Female,
			Unknown
		}

		public int Id { get; set; }

		public string FirstName { get; set; }

		public string LastName { get; set; }

		public GenderType Gender { get; set; }

		public int Height { get; set; }

		public int Weight { get; set; }

		public int Age { get; set; }

		public TestProtocolType TestProtocol { get; set; }
	}
}
